using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.TenantManagement;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using SoumaPrinter;
using SoumaPrinter.Web;
using Volo.Abp.Modularity;
using Volo.Abp.AspNetCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Claims;
using Volo.Abp.Uow;
using User = Volo.Abp.Identity.IdentityUser;
using System.Security.Claims;

if (args is ["--architecture"])
{
    Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture);
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseAutofac();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
await builder.AddApplicationAsync<WebModule>();
builder.Services.AddIdentityCore<User>().AddSignInManager();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Souma.Local";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

var app = builder.Build();
await app.InitializeApplicationAsync();
if (args is ["--setup"])
{
    await FirstAccount.CreateAsync(app.Services);
    return;
}
app.UseAuthentication();
app.Use(async (http, next) =>
{
    var current = http.RequestServices.GetRequiredService<ICurrentTenant>();
    var principal = http.RequestServices.GetRequiredService<ICurrentPrincipalAccessor>();
    var tenant = http.User.FindFirstValue(AbpClaimTypes.TenantId);
    using (current.Change(Guid.TryParse(tenant, out var id) ? id : null))
    using (principal.Change(http.User))
    {
        if (http.Request.Path == "/" || http.Request.Path.StartsWithSegments("/printers"))
        {
            http.Response.Headers.CacheControl = "no-store";
            if (http.User.Identity?.IsAuthenticated == true)
            {
                using var unit = http.RequestServices.GetRequiredService<IUnitOfWorkManager>().Begin();
                var users = http.RequestServices.GetRequiredService<UserManager<User>>();
                var user = await users.FindByIdAsync(http.User.FindFirstValue(AbpClaimTypes.UserId)!);
                var org = current.Id.HasValue
                    ? await http.RequestServices.GetRequiredService<ITenantStore>().FindAsync(current.Id.Value)
                    : null;
                if (org == null || !await Enabled(http, org) || user == null || !user.IsActive || user.TenantId != current.Id ||
                    user.SecurityStamp != http.User.FindFirstValue("stamp") || await users.IsLockedOutAsync(user))
                {
                    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    http.Response.Redirect("/");
                    return;
                }
                await unit.CompleteAsync();
            }
        }
        await next();
    }
});
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapPost("/printers", PrinterPanel.Save).RequireAuthorization();

app.MapPost("/login", async (HttpContext http, IAntiforgery csrf, ITenantStore tenants,
    ICurrentTenant current, IUnitOfWorkManager units, SignInManager<User> signIn) =>
{
    if (!await csrf.IsRequestValidAsync(http)) return Results.BadRequest();
    var form = await http.Request.ReadFormAsync();

    var login = form["username"].ToString().Trim();
    var password = form["password"].ToString();
    var denied = Results.Redirect("/?failed=1");
    if (login.Length is 0 or > 256 || password.Length is 0 or > 1024)
        return denied;

    using var unit = units.Begin(requiresNew: true);
    using var host = current.Change(null);
    var users = signIn.UserManager;
    var normalized = users.NormalizeName(login);
    var filters = http.RequestServices.GetRequiredService<IDataFilter>();
    var provider = http.RequestServices.GetRequiredService<IDbContextProvider<SoumaDbContext>>();
    var db = await provider.GetDbContextAsync();
    Guid?[] matches;
    // Only resolve the organization here. Identity verifies credentials inside that tenant.
    using (filters.Disable<IMultiTenant>())
    {
        matches = await db.Set<User>().AsNoTracking()
            .Where(x => !x.IsDeleted && x.TenantId != null && x.NormalizedUserName == normalized)
            .Select(x => x.TenantId).Take(2).ToArrayAsync(http.RequestAborted);
    }
    if (matches.Length != 1 || matches[0] is not Guid tenantId) return denied;
    var tenant = await tenants.FindAsync(tenantId);
    if (tenant == null || !await Enabled(http, tenant)) return denied;
    using var scope = current.Change(tenant.Id, tenant.Name);

    var user = await users.FindByNameAsync(login);
    if (user == null || user.TenantId != tenant.Id || !user.IsActive || user.TwoFactorEnabled)
        return denied;
    var result = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
    if (!result.Succeeded)
    {
        await unit.CompleteAsync();
        return denied;
    }
    var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme,
        AbpClaimTypes.UserName, AbpClaimTypes.Role);
    identity.AddClaim(new Claim(AbpClaimTypes.UserId, user.Id.ToString()));
    identity.AddClaim(new Claim(AbpClaimTypes.UserName, user.UserName!));
    identity.AddClaim(new Claim(AbpClaimTypes.TenantId, tenant.Id.ToString()));
    identity.AddClaim(new Claim("stamp", user.SecurityStamp!));
    identity.AddClaim(new Claim("org", tenant.Name));
    foreach (var role in await users.GetRolesAsync(user))
        identity.AddClaim(new Claim(AbpClaimTypes.Role, role));
    await unit.CompleteAsync();
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    return Results.Redirect("/");
});

app.MapPost("/logout", async (HttpContext http, IAntiforgery csrf) =>
{
    if (!await csrf.IsRequestValidAsync(http)) return Results.BadRequest();
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run("http://127.0.0.1:5188");

static async Task<bool> Enabled(HttpContext http, TenantConfiguration org)
{
    if (!org.IsActive) return false;
    using var host = http.RequestServices.GetRequiredService<ICurrentTenant>().Change(null);
    var tenant = await http.RequestServices.GetRequiredService<ITenantRepository>().FindAsync(org.Id);
    return tenant != null && tenant.GetProperty<bool>("IsActive", true);
}

[DependsOn(typeof(Volo.Abp.Autofac.AbpAutofacModule), typeof(SoumaDataModule), typeof(SoumaApplicationModule), typeof(AbpAspNetCoreModule))]
public class WebModule : AbpModule { }





