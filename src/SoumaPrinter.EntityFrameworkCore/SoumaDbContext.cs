using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.Modularity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Data;
namespace SoumaPrinter;

[DependsOn(typeof(SoumaDomainModule), typeof(AbpEntityFrameworkCoreSqlServerModule),
 typeof(AbpIdentityEntityFrameworkCoreModule), typeof(AbpTenantManagementEntityFrameworkCoreModule),
 typeof(AbpPermissionManagementEntityFrameworkCoreModule), typeof(AbpAuditLoggingEntityFrameworkCoreModule))]
public class SoumaDataModule : AbpModule
{
    public const string Local = @"Server=(localdb)\MSSQLLocalDB;Database=SoumaPrinterAbpDev;Integrated Security=true;TrustServerCertificate=true";
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<SoumaDbContext>();
        Configure<AbpDbConnectionOptions>(o => o.ConnectionStrings.Default = Environment.GetEnvironmentVariable("SOUMA_CONNECTION") ?? Local);
        Configure<AbpDbContextOptions>(o => o.UseSqlServer());
    }
}
[ConnectionStringName("Default")]
public class SoumaDbContext(DbContextOptions<SoumaDbContext> options) : AbpDbContext<SoumaDbContext>(options)
{
    public DbSet<Printer> Printers => Set<Printer>();
    public DbSet<PrintOrder> PrintOrders => Set<PrintOrder>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.ConfigureIdentity();
        b.ConfigureTenantManagement();
        b.ConfigurePermissionManagement();
        b.ConfigureAuditLogging();
        PrintingModel.Configure(b);
        var p = b.Entity<Printer>();
        p.ToTable("Printers", t => t.HasCheckConstraint("CK_Timeout", "TimeoutSeconds BETWEEN 1 AND 60"));
        p.Property(x => x.Code).HasMaxLength(60);
        p.Property(x => x.SerialNumber).HasMaxLength(100);
        p.Property(x => x.DongleSerial).HasMaxLength(100);
        p.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        p.HasIndex(x => new { x.TenantId, x.SerialNumber }).IsUnique().HasFilter("[SerialNumber] IS NOT NULL");
        var q = b.Entity<PrintOrder>();
        q.ToTable("PrintOrders");
        q.Property(x => x.RequestRef).HasMaxLength(96);
        q.Property(x => x.ItemRef).HasMaxLength(96);
        q.Property(x => x.Stamp).IsRowVersion();
        foreach (var name in new[] { "StartDate", "EndDate", "StartTime", "EndTime" }) q.Property<string>(name).HasColumnType(name.EndsWith("Date") ? "char(8)" : "char(6)");
        q.HasIndex(x => new { x.TenantId, x.RequestRef, x.ItemRef, x.IssueNo }).IsUnique();
        q.HasIndex(x => new { x.TenantId, x.Status, x.Weight, x.CreatedUtc });
        q.HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        foreach (var entity in b.Model.GetEntityTypes().Where(e => typeof(TenantRow).IsAssignableFrom(e.ClrType)).ToList())
        {
            var row = b.Entity(entity.ClrType);
            row.Property("TenantId").IsRequired();
            row.Property<string>("InsertDate").HasColumnType("char(8)").HasDefaultValueSql("FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR')");
            row.Property<string>("InsertTime").HasColumnType("char(6)").HasDefaultValueSql("FORMAT(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','HHmmss','en-US')");
            row.HasOne(typeof(Volo.Abp.TenantManagement.Tenant), null).WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
        }
    }
}
