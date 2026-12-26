using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using SoumaPrinter;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using Volo.Abp.Users;

namespace SoumaPrinter.Web;

public static class PrinterPanel
{
    public sealed record Row(Printer Device, PrinterClient Client, PrinterStatus State, PrinterCommand? Pending);

    public static async Task<List<Row>> Read(IServiceProvider services, Guid tenant)
    {
        using var unit = services.GetRequiredService<IUnitOfWorkManager>().Begin();
        var db = await services.GetRequiredService<IDbContextProvider<SoumaDbContext>>().GetDbContextAsync();
        var now = DateTime.UtcNow;
        var rows = await (from p in db.Printers.AsNoTracking().IgnoreAutoIncludes()
                          join c in db.Set<PrinterClient>() on p.ClientId equals c.Id
                          join s in db.Set<PrinterStatus>() on p.Id equals s.PrinterId
                          where p.TenantId == tenant && c.TenantId == tenant && s.TenantId == tenant
                          orderby p.Code
                          select new Row(p,c,s,db.Set<PrinterCommand>().Where(x =>
                              x.TenantId == tenant && x.PrinterId == p.Id && x.BootId == s.BootId &&
                              x.CommandStatus == 0 && x.ExpiresUtc > now &&
                              (x.CommandType == "Lock" || x.CommandType == "Unlock"))
                              .OrderByDescending(x => x.CreatedUtc).FirstOrDefault())).ToListAsync();
        await unit.CompleteAsync();
        return rows;
    }

    public static async Task<IResult> Save(HttpContext http, IAntiforgery csrf, ICurrentTenant current,
        ICurrentUser user, IPermissionChecker permissions, IUnitOfWorkManager units,
        IDbContextProvider<SoumaDbContext> provider)
    {
        if (!await csrf.IsRequestValidAsync(http)) return Results.BadRequest();
        if (current.Id is not Guid tenant || user.Id is not Guid actor || user.TenantId != tenant)
            return Results.StatusCode(403);
        var form = await http.Request.ReadFormAsync();
        string Field(string key) => form[key].ToString().Trim();
        var action = Field("action");
        bool locking = action is "Lock" or "Unlock";
        if (!await permissions.IsGrantedAsync(locking ? "Souma.Lock" : "Souma.Printers"))
            return Results.StatusCode(403);
        static IResult Back(string result) => Results.Redirect("/?printer=" + result + "#devices");
        using var unit = units.Begin(requiresNew:true, isTransactional:true,
            isolationLevel:System.Data.IsolationLevel.Serializable);
        var db = await provider.GetDbContextAsync();
        try
        {
            Printer printer;
            PrinterStatus status;
            PrinterClient client;
            if (action == "create")
            {
                client = PrinterClient.Create(tenant, Field("machine"), Field("principal"));
                client.Approve(actor);
                printer = new Printer(client, Field("code"), Field("title"), Field("model"));
                status = new PrinterStatus(printer);
                db.AddRange(client, printer, status);
            }
            else
            {
                if (!Guid.TryParse(Field("id"), out var id)) return Results.BadRequest();
                var target = await db.Printers.IgnoreAutoIncludes().SingleOrDefaultAsync(x => x.Id == id && x.TenantId == tenant);
                if (target == null) return Results.NotFound();
                printer = target;
                status = await db.Set<PrinterStatus>().SingleAsync(x => x.TenantId == tenant && x.PrinterId == id);
                client = await db.Set<PrinterClient>().SingleAsync(x => x.TenantId == tenant && x.Id == printer.ClientId);
                if (Field("boot") != status.BootId.ToString()) return Back("stale");
                if (locking)
                {
                    var now = DateTime.UtcNow;
                    var unlock = action == "Unlock";
                    if (unlock && (!printer.Active || !client.IsOperational() || !status.IsOnline(now)
                        || !status.LicenseValid || status.Mode != QueueMode.Stopped || status.Running))
                        return Back("offline");
                    var command = new PrinterCommand(status, unlock ? Control.Unlock : Control.Lock,
                        Guid.NewGuid(), actor, now);
                    var pending = await db.Set<PrinterCommand>().Where(x => x.TenantId == tenant &&
                        x.PrinterId == id && x.BootId == status.BootId && x.CommandStatus == 0 &&
                        x.ExpiresUtc > now).ToListAsync();
                    if (pending.Any(x => x.CommandType == "Lock" || (unlock && x.CommandType == "Unlock")))
                        return Back("pending");
                    foreach (var old in pending) old.SupersedeBy(command);
                    db.Add(command);
                }
                else if (action == "activate") printer.Activate(client);
                else if (action == "deactivate") printer.Deactivate(status);
                else if (action == "edit") printer.Rename(Field("title"));
                else return Results.BadRequest();
            }
            if (action is "create" or "edit" && printer.Locked && status.Mode == QueueMode.Stopped)
            {
                if (!int.TryParse(Field("timeout"), out var seconds)) return Back("invalid");
                printer.ChangeTimeout(status, seconds);
                printer.SetDuplex(status, form.ContainsKey("duplex"));
                printer.ChangeHardwareModel(status, Field("model"));
                printer.SetHardwareIdentity(status, Field("serial"), Field("dongle"));
            }
            await db.SaveChangesAsync();
            await unit.CompleteAsync();
            return Back(locking ? "sent" : "saved");
        }
        catch (DbUpdateConcurrencyException) { return Back("stale"); }
        catch (DbUpdateException) { return Back("conflict"); }
        catch (InvalidOperationException) { return Back("invalid"); }
    }
}
