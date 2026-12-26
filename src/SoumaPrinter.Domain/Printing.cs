using Volo.Abp.Domain.Entities;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Identity;
using Volo.Abp.TenantManagement;
using Volo.Abp.PermissionManagement;
using Volo.Abp.AuditLogging;
namespace SoumaPrinter;

[DependsOn(typeof(AbpIdentityDomainModule), typeof(AbpTenantManagementDomainModule),
 typeof(AbpPermissionManagementDomainModule), typeof(AbpAuditLoggingDomainModule))]
public class SoumaDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
      => Configure<AbpMultiTenancyOptions>(o => o.IsEnabled = true);
}

public abstract class TenantRow : Entity<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public DateTime CreatedUtc { get; protected set; } = DateTime.UtcNow;
    protected void RequireTenant(params TenantRow[] rows)
    {
        if (TenantId is null || rows.Any(row => row.TenantId != TenantId))
            throw new InvalidOperationException("Tenant mismatch");
    }
    protected static void Require(bool valid, string reason)
    {
        if (!valid) throw new InvalidOperationException(reason);
    }
    protected TenantRow() { }
    protected TenantRow(Guid tenant) : base(Guid.NewGuid())
    {
        if (tenant == Guid.Empty) throw new ArgumentException(nameof(tenant));
        TenantId = tenant;
    }
}

