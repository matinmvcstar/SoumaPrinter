#if SOUMA_X86
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace SoumaPrinter;

internal sealed class SoumaMonitor(IServiceScopeFactory scopes, IConfiguration config,
    ILogger<SoumaMonitor> log) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken token)
    {
        var result = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try { Run(token); result.SetResult(); }
            catch (Exception ex) { result.SetException(ex); }
        }) { IsBackground = true, Name = "Souma SDK" };
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return result.Task;
    }

    private void Run(CancellationToken token)
    {
        var tenant = Guid.Parse(config["Souma:TenantId"]!);
        var client = Guid.Parse(config["Souma:ClientGuid"]!);
        var folder = config["Souma:DataFolder"]!;
        using var mutex = new Mutex(false, @"Global\SoumaPrinter-" + client);
        try { if (!mutex.WaitOne(0)) throw new InvalidOperationException("Device already in use."); }
        catch (AbandonedMutexException) { }
        try
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using var device = new SoumaDevice();
                    bool first = true;
                    do
                    {
                        using var scope = scopes.CreateScope();
                        var sp = scope.ServiceProvider;
                        using var org = sp.GetRequiredService<ICurrentTenant>().Change(tenant);
                        using var unit = sp.GetRequiredService<IUnitOfWorkManager>().Begin();
                        var db = sp.GetRequiredService<IDbContextProvider<SoumaDbContext>>()
                            .GetDbContextAsync().GetAwaiter().GetResult();
                        var pc = db.Set<PrinterClient>().Single(x => x.TenantId == tenant && x.ClientGuid == client);
                        pc.EnsureOperational();
                        if (!string.Equals(pc.MachineName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("Client mismatch.");
                        var printer = db.Printers.IgnoreAutoIncludes().Single(x => x.TenantId == tenant && x.ClientId == pc.Id);
                        var status = db.Set<PrinterStatus>().Single(x => x.TenantId == tenant && x.PrinterId == printer.Id);
                        if (first)
                        {
                            device.Connect(folder);
                            status.Restart();
                            first = false;
                        }
                        var snapshot = device.Read(printer);
                        // Hardware detection alone cannot attest an offline license.
                        status.Heartbeat(status.BootId, DateTime.UtcNow, snapshot.Ready, false,
                            typeof(SoumaMonitor).Assembly.GetName().Version!.ToString(), snapshot.Sensors);
                        var pending = db.Set<PrinterCommand>().Where(x => x.TenantId == tenant &&
                            x.PrinterId == printer.Id && x.CommandStatus == 0 &&
                            (x.CommandType == "Lock" || x.CommandType == "Unlock")).ToList();
                        foreach (var command in pending.OrderBy(x => x.CreatedUtc))
                        {
                            var now = DateTime.UtcNow;
                            if (command.Expire(now)) continue;
                            if (command.BootId == status.BootId && command.CommandType == "Lock")
                                device.SetLock(true, null);
                            command.ApplyTo(printer, status, now);
                        }
                        if (snapshot.Locked) status.ObserveHardwareLock(printer);
                        unit.CompleteAsync().GetAwaiter().GetResult();
                    } while (!token.WaitHandle.WaitOne(TimeSpan.FromSeconds(5)));
                }
                catch (Exception failure)
                {
                    log.LogWarning("Device monitor unavailable ({Type}).", failure.GetType().Name);
                    token.WaitHandle.WaitOne(TimeSpan.FromSeconds(10));
                }
            }
        }
        finally { mutex.ReleaseMutex(); }
    }
}
#endif


