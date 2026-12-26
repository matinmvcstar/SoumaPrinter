using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
namespace SoumaPrinter;

internal static class PrintingModel
{
    public static void Configure(ModelBuilder b)
    {
        b.Entity<Region>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Regions");
            e.Property(x => x.Code).HasColumnType("varchar(40)");
            e.Property(x => x.Title).HasColumnType("nvarchar(120)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<Branch>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Branches");
            e.Property(x => x.Code).HasColumnType("varchar(40)");
            e.Property(x => x.Title).HasColumnType("nvarchar(120)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<SecurityPolicy>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("SecurityPolicies");
            e.Property(x => x.Rules).HasColumnType("nvarchar(max)");
        });
        b.Entity<Session>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Sessions");
            e.Property(x => x.TokenHash).HasColumnType("binary(32)");
            e.HasIndex(x => new { x.TenantId, x.TokenHash }).IsUnique();
            e.Property(x => x.IpAddress).HasColumnType("varchar(45)");
            e.Property(x => x.Machine).HasColumnType("nvarchar(128)");
        });
        b.Entity<AccessRule>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("AccessRules");
            e.Property(x => x.NetworkRange).HasColumnType("varchar(64)");
            e.Property(x => x.MachineIdentity).HasColumnType("nvarchar(200)");
        });
        b.Entity<CardType>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("CardTypes");
            e.Property(x => x.Code).HasColumnType("varchar(50)");
            e.Property(x => x.Title).HasColumnType("nvarchar(100)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<RequestType>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("RequestTypes");
            e.Property(x => x.Code).HasColumnType("varchar(50)");
            e.Property(x => x.Title).HasColumnType("nvarchar(100)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<Priority>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Priorities");
            e.Property(x => x.Code).HasColumnType("varchar(40)");
            e.Property(x => x.Title).HasColumnType("nvarchar(100)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<CardModel>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("CardModels");
            e.Property(x => x.Code).HasColumnType("varchar(50)");
            e.Property(x => x.Title).HasColumnType("nvarchar(150)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<UserModel>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("UserModels");
            e.HasIndex(x => new { x.TenantId, x.UserId, x.ModelId }).IsUnique();
        });
        b.Entity<EzCadJob>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("EzCadJobs");
            e.Property(x => x.JobCode).HasColumnType("varchar(50)");
            e.Property(x => x.Title).HasColumnType("nvarchar(150)");
            e.Property(x => x.Side).HasColumnType("char(1)");
            e.Property(x => x.FileName).HasColumnType("nvarchar(240)");
            e.Property(x => x.Ciphertext).HasColumnType("varbinary(max)");
            e.Property(x => x.KeyRef).HasColumnType("nvarchar(200)");
            e.Property(x => x.FileHash).HasColumnType("binary(32)");
            e.Property(x => x.RequiresSdk).HasColumnType("nvarchar(120)");
            e.HasIndex(x => new { x.TenantId, x.ModelId, x.Side, x.JobCode, x.VersionNo }).IsUnique();
        });
        b.Entity<FormVersion>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("FormVersions");
            // Reject stale edits and publishing a layout changed by another session.
            e.Property(x => x.Published).IsConcurrencyToken();
            e.Property(x => x.LayoutJson).HasColumnType("nvarchar(max)").IsConcurrencyToken();
            e.HasIndex(x => new { x.TenantId, x.ModelId, x.VersionNo }).IsUnique();
        });
        b.Entity<FormField>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("FormFields");
            e.Property(x => x.FieldKey).HasColumnType("varchar(80)");
            e.Property(x => x.Label).HasColumnType("nvarchar(150)");
            e.Property(x => x.DataKind).HasColumnType("varchar(40)");
            e.Property(x => x.RulesJson).HasColumnType("nvarchar(max)");
            e.Property(x => x.FrontVariable).HasColumnType("nvarchar(120)");
            e.Property(x => x.BackVariable).HasColumnType("nvarchar(120)");
            e.HasIndex(x => new { x.TenantId, x.FormId, x.FieldKey }).IsUnique();
        });
        b.Entity<PrinterClient>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Clients");
            e.HasIndex(x => new { x.TenantId, x.ClientGuid }).IsUnique();
            e.Property(x => x.MachineName).HasColumnType("nvarchar(150)");
            e.HasIndex(x => new { x.TenantId, x.ServicePrincipal }).IsUnique();
        });
        b.Entity<Printer>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Printers");
            e.HasIndex(x => new { x.TenantId, x.ClientId }).IsUnique();
            e.Property(x => x.Title).HasColumnType("nvarchar(150)");
            e.Property(x => x.HardwareModel).HasColumnType("nvarchar(100)");
            e.Property(x => x.SdkVersion).HasColumnType("varchar(50)");
            e.Property(x => x.SettingsJson).HasColumnType("nvarchar(max)");
        });
        b.Entity<PrinterBranch>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrinterBranches");
            e.HasIndex(x => new { x.TenantId, x.PrinterId, x.BranchId }).IsUnique();
        });
        b.Entity<PrinterModel>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrinterModels");
            e.HasIndex(x => new { x.TenantId, x.PrinterId, x.ModelId }).IsUnique();
        });
        b.Entity<License>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Licenses");
            e.Property(x => x.SignedPayload).HasColumnType("varbinary(max)");
        });
        b.Entity<LicenseEvent>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("LicenseEvents");
            e.Property(x => x.EventCode).HasColumnType("varchar(50)");
            e.Property(x => x.Reason).HasColumnType("nvarchar(255)");
        });
        b.Entity<PrinterStatus>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrinterStatus");
            e.HasIndex(x => new { x.TenantId, x.PrinterId }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.BootId });
            e.Property(x => x.ServiceVersion).HasColumnType("varchar(50)");
            e.Property(x => x.SensorsJson).HasColumnType("nvarchar(max)");
            e.Property(x => x.LastError).HasColumnType("varchar(80)");
            e.Property(x => x.Stamp).IsRowVersion();
        });
        b.Entity<PrinterCommand>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrinterCommands");
            e.Property(x => x.CommandStatus).IsConcurrencyToken();
            e.HasIndex(x => new { x.TenantId, x.CommandKey }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.GroupKey });
            e.HasIndex(x => new { x.TenantId, x.BootId });
            e.Property(x => x.CommandType).HasColumnType("varchar(25)");
            e.Property(x => x.ResultCode).HasColumnType("varchar(60)");
            e.HasIndex(x => new { x.TenantId, x.GroupKey, x.PrinterId }).IsUnique();
        });
        b.Entity<PrinterEvent>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrinterEvents");
            e.Property(x => x.EventCode).HasColumnType("varchar(60)");
            e.Property(x => x.Details).HasColumnType("nvarchar(512)");
        });
        b.Entity<SoftwarePackage>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("SoftwarePackages");
            e.Property(x => x.VersionCode).HasColumnType("varchar(40)");
            e.Property(x => x.Component).HasColumnType("varchar(60)");
            e.Property(x => x.PackageHash).HasColumnType("binary(32)");
            e.Property(x => x.Signature).HasColumnType("varbinary(max)");
            e.Property(x => x.PackageRef).HasColumnType("nvarchar(256)");
            e.HasIndex(x => new { x.TenantId, x.Component, x.VersionCode }).IsUnique();
        });
        b.Entity<Deployment>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("Deployments");
            e.Property(x => x.ResultCode).HasColumnType("varchar(60)");
        });
        b.Entity<DataSource>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("DataSources");
            e.Property(x => x.Title).HasColumnType("nvarchar(120)");
            e.Property(x => x.Kind).HasColumnType("varchar(20)");
            e.Property(x => x.SecretRef).HasColumnType("nvarchar(180)");
        });
        b.Entity<ApiContract>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ApiContracts");
            e.Property(x => x.Protocol).HasColumnType("varchar(20)");
            e.Property(x => x.DeliveryMode).HasColumnType("varchar(10)");
            e.Property(x => x.ConfigJson).HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.TenantId, x.SourceId, x.VersionNo }).IsUnique();
        });
        b.Entity<FieldMapping>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("FieldMappings");
            e.Property(x => x.Direction).HasColumnType("char(1)");
            e.Property(x => x.ExternalKey).HasColumnType("nvarchar(200)");
            e.Property(x => x.InternalKey).HasColumnType("varchar(80)");
            e.Property(x => x.RuleJson).HasColumnType("nvarchar(max)");
            e.HasIndex(x => new { x.TenantId, x.ContractId, x.Direction, x.InternalKey }).IsUnique();
        });
        b.Entity<ImportRun>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ImportRuns");
            e.Property(x => x.SourceReference).HasColumnType("nvarchar(180)");
        });
        b.Entity<PrintBatch>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintBatches");
            e.Property(x => x.GroupCode).HasColumnType("nvarchar(100)");
            e.Property(x => x.GroupName).HasColumnType("nvarchar(160)");
            e.HasIndex(x => new { x.TenantId, x.SourceId, x.GroupCode }).IsUnique();
        });
        b.Entity<PrintOrder>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintOrders");
            e.HasIndex(x => new { x.TenantId, x.OrderKey }).IsUnique();
            e.Property(x => x.ReservationRef).HasColumnType("nvarchar(128)");
            e.Property(x => x.LastFour).HasColumnType("char(4)");
            e.HasIndex(x => new { x.TenantId, x.RequestRef, x.ItemRef, x.IssueNo }).IsUnique();
        });
        b.Entity<PrintOrderData>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintOrderData");
            e.HasIndex(x => new { x.TenantId, x.OrderId }).IsUnique();
            e.Property(x => x.KeyRef).HasColumnType("nvarchar(200)");
            e.Property(x => x.FirstName).HasColumnType("varbinary(512)");
            e.Property(x => x.LastName).HasColumnType("varbinary(512)");
            e.Property(x => x.PanNo).HasColumnType("varbinary(256)");
            e.Property(x => x.ExpDate).HasColumnType("varbinary(256)");
            e.Property(x => x.PartA).HasColumnType("varbinary(1200)");
            e.Property(x => x.PartB).HasColumnType("varbinary(1200)");
            e.Property(x => x.PartC).HasColumnType("varbinary(1200)");
            e.Property(x => x.PartD).HasColumnType("varbinary(1200)");
            e.Property(x => x.OptionalText).HasColumnType("varbinary(max)");
            e.Property(x => x.DynamicFields).HasColumnType("varbinary(max)");
        });
        b.Entity<PrintAttempt>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintAttempts");
            e.HasIndex(x => new { x.TenantId, x.AttemptKey }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.BootId });
            e.Property(x => x.ErrorCode).HasColumnType("varchar(60)");
        });
        b.Entity<PrintStatusHistory>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintStatusHistory");
        });
        b.Entity<PrintTransfer>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("PrintTransfers");
            e.Property(x => x.Reason).HasColumnType("nvarchar(300)");
        });
        b.Entity<ReprintRequest>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ReprintRequests");
            e.Property(x => x.Reason).HasColumnType("nvarchar(300)");
            e.Property(x => x.Decision).HasColumnType("char(1)");
        });
        b.Entity<OperatorReview>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("OperatorReviews");
            e.HasIndex(x => new { x.TenantId, x.AttemptId }).IsUnique();
            e.Property(x => x.Resolution).HasColumnType("varchar(20)");
            e.Property(x => x.Note).HasColumnType("nvarchar(500)");
        });
        b.Entity<ErrorCatalog>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ErrorCatalog");
            e.Property(x => x.Code).HasColumnType("varchar(60)");
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
            e.Property(x => x.Title).HasColumnType("nvarchar(200)");
            e.Property(x => x.Guidance).HasColumnType("nvarchar(max)");
        });
        b.Entity<ErrorLog>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ErrorLogs");
            e.Property(x => x.DeviceCode).HasColumnType("varchar(60)");
            e.Property(x => x.Details).HasColumnType("nvarchar(512)");
        });
        b.Entity<BankOutbox>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("BankOutbox");
            e.HasIndex(x => new { x.TenantId, x.OrderId }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.DeliveryKey }).IsUnique();
            e.Property(x => x.ResponseRef).HasColumnType("nvarchar(128)");
        });
        b.Entity<ApiTransaction>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ApiTransactions");
            e.HasIndex(x => new { x.TenantId, x.CorrelationId });
            e.Property(x => x.Operation).HasColumnType("varchar(50)");
            e.Property(x => x.BankCode).HasColumnType("varchar(80)");
        });
        b.Entity<StatusLabel>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("StatusLabels");
            e.Property(x => x.Category).HasColumnType("varchar(32)");
            e.Property(x => x.Title).HasColumnType("nvarchar(100)");
            e.Property(x => x.Color).HasColumnType("char(7)");
            e.Property(x => x.Icon).HasColumnType("varchar(60)");
            e.HasIndex(x => new { x.TenantId, x.Category, x.Code }).IsUnique();
        });
        b.Entity<ReportDefinition>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ReportDefinitions");
            e.Property(x => x.Title).HasColumnType("nvarchar(150)");
            e.Property(x => x.LayoutJson).HasColumnType("nvarchar(max)");
            e.Property(x => x.ScheduleCode).HasColumnType("varchar(20)");
        });
        b.Entity<ArchivedReport>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("ReportArchive");
            e.Property(x => x.FromDate).HasColumnType("char(8)");
            e.Property(x => x.ToDate).HasColumnType("char(8)");
            e.Property(x => x.FileType).HasColumnType("varchar(8)");
            e.Property(x => x.EncryptedFile).HasColumnType("varbinary(max)");
            e.Property(x => x.KeyRef).HasColumnType("nvarchar(200)");
            e.Property(x => x.FileHash).HasColumnType("binary(32)");
        });
        b.Entity<StockMovement>(e =>
        {
            e.ConfigureByConvention();
            e.ToTable("StockMovements");
            e.Property(x => x.MovementType).HasColumnType("varchar(30)");
        });
        b.Entity<Branch>().HasOne<Region>().WithMany().HasForeignKey(x => new { x.TenantId, x.RegionId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<UserModel>().HasOne<CardModel>().WithMany().HasForeignKey(x => new { x.TenantId, x.ModelId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EzCadJob>().HasOne<CardModel>().WithMany().HasForeignKey(x => new { x.TenantId, x.ModelId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FormVersion>().HasOne<CardModel>().WithMany().HasForeignKey(x => new { x.TenantId, x.ModelId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        // FormVersion -> FormFields

        b.Entity<FormVersion>()
            .HasMany(x => x.Fields)
            .WithOne()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.FormId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<FormVersion>()
            .Navigation(x => x.Fields)
            .HasField("_fields")
            .UsePropertyAccessMode(
                PropertyAccessMode.Field)
            .AutoInclude();
        b.Entity<Printer>().HasOne<PrinterClient>().WithMany().HasForeignKey(x => new { x.TenantId, x.ClientId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Printer>().HasMany(x => x.Branches).WithOne()
            .HasForeignKey(x => new { x.TenantId, x.PrinterId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<Printer>().Navigation(x => x.Branches)
            .HasField("_branches").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        b.Entity<PrinterBranch>().HasOne<Branch>().WithMany().HasForeignKey(x => new { x.TenantId, x.BranchId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Printer>().HasMany(x => x.Models).WithOne()
            .HasForeignKey(x => new { x.TenantId, x.PrinterId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<Printer>().Navigation(x => x.Models)
            .HasField("_models").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        b.Entity<PrinterModel>().HasOne<CardModel>().WithMany().HasForeignKey(x => new { x.TenantId, x.ModelId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<License>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LicenseEvent>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LicenseEvent>().HasOne<License>().WithMany().HasForeignKey(x => new { x.TenantId, x.LicenseId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrinterStatus>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrinterCommand>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrinterEvent>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Deployment>().HasOne<SoftwarePackage>().WithMany().HasForeignKey(x => new { x.TenantId, x.PackageId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Deployment>().HasOne<PrinterClient>().WithMany().HasForeignKey(x => new { x.TenantId, x.ClientId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ApiContract>().HasOne<DataSource>().WithMany().HasForeignKey(x => new { x.TenantId, x.SourceId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FieldMapping>().HasOne<ApiContract>().WithMany().HasForeignKey(x => new { x.TenantId, x.ContractId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ImportRun>().HasOne<ApiContract>().WithMany().HasForeignKey(x => new { x.TenantId, x.ContractId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintBatch>().HasOne<DataSource>().WithMany().HasForeignKey(x => new { x.TenantId, x.SourceId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<Branch>().WithMany().HasForeignKey(x => new { x.TenantId, x.BranchId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<DataSource>().WithMany().HasForeignKey(x => new { x.TenantId, x.SourceId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<ApiContract>().WithMany().HasForeignKey(x => new { x.TenantId, x.ContractId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<PrintBatch>().WithMany().HasForeignKey(x => new { x.TenantId, x.BatchId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OriginalOrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<CardModel>().WithMany().HasForeignKey(x => new { x.TenantId, x.ModelId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<CardType>().WithMany().HasForeignKey(x => new { x.TenantId, x.CardTypeId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<RequestType>().WithMany().HasForeignKey(x => new { x.TenantId, x.RequestTypeId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<Priority>().WithMany().HasForeignKey(x => new { x.TenantId, x.PriorityId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<FormVersion>().WithMany().HasForeignKey(x => new { x.TenantId, x.FormId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<EzCadJob>().WithMany().HasForeignKey(x => new { x.TenantId, x.FrontJobId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrder>().HasOne<EzCadJob>().WithMany().HasForeignKey(x => new { x.TenantId, x.BackJobId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintOrderData>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintAttempt>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintAttempt>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintStatusHistory>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintStatusHistory>().HasOne<PrintAttempt>().WithMany().HasForeignKey(x => new { x.TenantId, x.AttemptId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintTransfer>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintTransfer>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.FromPrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintTransfer>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.ToPrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReprintRequest>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReprintRequest>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.NewOrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OperatorReview>().HasOne<PrintAttempt>().WithMany().HasForeignKey(x => new { x.TenantId, x.AttemptId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ErrorLog>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ErrorLog>().HasOne<PrintAttempt>().WithMany().HasForeignKey(x => new { x.TenantId, x.AttemptId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ErrorLog>().HasOne<ErrorCatalog>().WithMany().HasForeignKey(x => new { x.TenantId, x.ErrorId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<BankOutbox>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ApiTransaction>().HasOne<ApiContract>().WithMany().HasForeignKey(x => new { x.TenantId, x.ContractId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ApiTransaction>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ArchivedReport>().HasOne<ReportDefinition>().WithMany().HasForeignKey(x => new { x.TenantId, x.ReportId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<StockMovement>().HasOne<Branch>().WithMany().HasForeignKey(x => new { x.TenantId, x.BranchId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<StockMovement>().HasOne<Printer>().WithMany().HasForeignKey(x => new { x.TenantId, x.PrinterId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<StockMovement>().HasOne<PrintOrder>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrderId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PrintAttempt>().HasIndex(x => new { x.TenantId, x.OrderId }).IsUnique().HasFilter("[FinishedUtc] IS NULL");
        b.Entity<PrintAttempt>().HasIndex(x => new { x.TenantId, x.PrinterId }).IsUnique().HasFilter("[FinishedUtc] IS NULL");
        b.Entity<EzCadJob>().HasIndex(x => new { x.TenantId, x.ModelId, x.Side }).IsUnique().HasFilter("[IsDefault]=1");
        b.Entity<EzCadJob>().ToTable(t => t.HasCheckConstraint("CK_Template", "RIGHT(FileName,4)='.ezd' AND Side IN ('F','B')"));
    }
}


