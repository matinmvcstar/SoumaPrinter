SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRAN;
IF EXISTS(SELECT 1 FROM sys.tables WHERE is_ms_shipped=0) THROW 51000,'Baseline requires an empty database',1;

-- استقرار و دسترسی
CREATE TABLE dbo.Deployment (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Mode varchar(12) not null check(Mode in ('LAN','Standalone')),
    check(Id=1)
);
CREATE TABLE dbo.Banks (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Code varchar(40) not null unique,
    Title nvarchar(160) not null,
    IsBank bit not null default 1,
    Active bit not null default 1,
    RetentionDays int check(RetentionDays>=0)
);
CREATE TABLE dbo.Regions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Code varchar(40) not null,
    Title nvarchar(120) not null,
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.Branches (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    RegionId bigint not null,
    Code varchar(40) not null,
    Title nvarchar(120) not null,
    foreign key(BankId,RegionId) references Regions(BankId,Id),
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.Users (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    LoginName nvarchar(100) not null unique,
    DisplayName nvarchar(150) not null,
    PasswordHash varchar(512) not null,
    Active bit not null default 1,
    Failures int not null default 0,
    LockUntil datetime2,
    SecurityStamp uniqueidentifier not null default newid()
);
CREATE TABLE dbo.Roles (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Code varchar(60) not null unique,
    Title nvarchar(120) not null,
    BankId bigint null references dbo.Banks(Id),
    BuiltIn bit not null default 0
);
CREATE TABLE dbo.Permissions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Code varchar(100) not null unique,
    Delegable bit not null default 0
);
CREATE TABLE dbo.UserRoles (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    RoleId bigint not null references dbo.Roles(Id),
    unique(UserId,RoleId)
);
CREATE TABLE dbo.RolePermissions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    RoleId bigint not null references dbo.Roles(Id),
    PermissionId bigint not null references dbo.Permissions(Id),
    unique(RoleId,PermissionId)
);
CREATE TABLE dbo.UserBanks (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    BankId bigint not null references dbo.Banks(Id),
    unique(UserId,BankId)
);
CREATE TABLE dbo.SecurityPolicies (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id) unique,
    MinLength int not null default 15,
    MaxFailures int not null default 5,
    LockMinutes int not null default 15,
    IdleMinutes int not null default 15,
    MaxSessions int not null default 1,
    Rules nvarchar(max) check(isjson(Rules)=1)
);
CREATE TABLE dbo.PasswordHistory (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    PasswordHash varchar(512) not null
);
CREATE TABLE dbo.Sessions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    TokenHash binary(32) not null unique,
    IpAddress varchar(45) not null,
    Machine nvarchar(128),
    ExpiresAt datetime2 not null,
    RevokedAt datetime2
);
CREATE TABLE dbo.AccessRules (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    NetworkRange varchar(64),
    MachineIdentity nvarchar(200),
    check(NetworkRange is not null or MachineIdentity is not null)
);
CREATE TABLE dbo.AuditLogs (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint null references dbo.Users(Id),
    PrincipalName sysname not null default original_login(),
    ActionCode varchar(80) not null,
    EntityName sysname not null,
    EntityKey nvarchar(128),
    Succeeded bit not null,
    CorrelationId uniqueidentifier not null default newid(),
    SafeSummary nvarchar(512)
);

-- قالب و فرم
CREATE TABLE dbo.CardTypes (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Code varchar(50) not null,
    Title nvarchar(100) not null,
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.RequestTypes (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Code varchar(50) not null,
    Title nvarchar(100) not null,
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.Priorities (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Code varchar(40) not null,
    Title nvarchar(100) not null,
    Weight int not null,
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.CardModels (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Code varchar(50) not null,
    Title nvarchar(150) not null,
    Active bit not null default 1,
    PreviewMode tinyint not null default 0 check(PreviewMode between 0 and 2),
    unique(BankId,Code),
    unique(BankId,Id)
);
CREATE TABLE dbo.UserModels (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    UserId bigint not null references dbo.Users(Id),
    ModelId bigint not null references dbo.CardModels(Id),
    unique(UserId,ModelId)
);
CREATE TABLE dbo.EzCadJobs (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ModelId bigint not null references dbo.CardModels(Id),
    JobCode varchar(50) not null,
    Title nvarchar(150) not null,
    Side char(1) not null check(Side in ('F','B')),
    VersionNo int not null check(VersionNo>0),
    FileName nvarchar(240) not null check(right(FileName,4)='.ezd'),
    Ciphertext varbinary(max) not null check(datalength(Ciphertext)>0),
    KeyRef nvarchar(200) not null,
    FileHash binary(32) not null,
    CreatedBy bigint not null references dbo.Users(Id),
    ApprovedBy bigint null references dbo.Users(Id),
    Active bit not null default 0,
    IsDefault bit not null default 0,
    RequiresSdk nvarchar(120),
    check(Active=0 or ApprovedBy is not null),
    check(IsDefault=0 or Active=1),
    unique(ModelId,Side,JobCode,VersionNo),
    unique(ModelId,Id)
);
CREATE TABLE dbo.FormVersions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ModelId bigint not null references dbo.CardModels(Id),
    VersionNo int not null,
    LayoutJson nvarchar(max) not null check(isjson(LayoutJson)=1),
    CreatedBy bigint not null references dbo.Users(Id),
    Published bit not null default 0,
    unique(ModelId,VersionNo),
    unique(ModelId,Id)
);
CREATE TABLE dbo.FormFields (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    FormId bigint not null references dbo.FormVersions(Id),
    FieldKey varchar(80) not null,
    Label nvarchar(150) not null,
    DataKind varchar(40) not null,
    Position int not null,
    Required bit not null default 0,
    Sensitive bit not null default 0,
    RulesJson nvarchar(max) check(isjson(RulesJson)=1),
    FrontVariable nvarchar(120),
    BackVariable nvarchar(120),
    unique(FormId,FieldKey)
);

-- تجهیزات و مجوز
CREATE TABLE dbo.Clients (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ClientGuid uniqueidentifier not null default newid() unique,
    MachineName nvarchar(150) not null,
    ServicePrincipal sysname not null unique,
    Active bit not null default 1,
    ApprovedBy bigint null references dbo.Users(Id)
);
CREATE TABLE dbo.Printers (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ClientId bigint not null references dbo.Clients(Id) unique,
    Code varchar(50) not null unique,
    Title nvarchar(150) not null,
    HardwareModel nvarchar(100) not null,
    SerialNumber nvarchar(100),
    DongleSerial nvarchar(100),
    Active bit not null default 0,
    Locked bit not null default 1,
    TimeoutSeconds int not null default 60 check(TimeoutSeconds between 1 and 60),
    Duplex bit not null default 1,
    SdkVersion varchar(50),
    SettingsJson nvarchar(max) check(isjson(SettingsJson)=1)
);
CREATE TABLE dbo.PrinterBranches (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id),
    BranchId bigint not null references dbo.Branches(Id),
    unique(PrinterId,BranchId)
);
CREATE TABLE dbo.PrinterModels (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id),
    ModelId bigint not null references dbo.CardModels(Id),
    unique(PrinterId,ModelId)
);
CREATE TABLE dbo.Licenses (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id),
    SignedPayload varbinary(max) not null,
    ValidFrom datetime2 not null,
    ExpiresAt datetime2,
    RevokedAt datetime2,
    check(ExpiresAt is null or ExpiresAt>ValidFrom)
);
CREATE TABLE dbo.LicenseEvents (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id),
    LicenseId bigint null references dbo.Licenses(Id),
    UserId bigint null references dbo.Users(Id),
    EventCode varchar(50) not null,
    Reason nvarchar(255)
);
CREATE TABLE dbo.PrinterStatus (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id) unique,
    BootId uniqueidentifier not null default newid(),
    HeartbeatUtc datetime2,
    Running bit not null default 0,
    QueueStatus tinyint not null default 0 check(QueueStatus<=8),
    DeviceReady bit not null default 0,
    LicenseValid bit not null default 0,
    CurrentStep tinyint not null default 0,
    ServiceVersion varchar(50),
    SensorsJson nvarchar(max) check(isjson(SensorsJson)=1),
    LastError varchar(80),
    Stamp rowversion
);
CREATE TABLE dbo.PrinterCommands (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    CommandKey uniqueidentifier not null default newid() unique,
    GroupKey uniqueidentifier not null,
    PrinterId bigint not null references dbo.Printers(Id),
    BootId uniqueidentifier not null,
    CommandType varchar(25) not null check(CommandType in ('Start','Stop','Pause','Resume','CheckDevice','RefreshSettings','ConfirmError','Reconnect','TestDevice','Lock','Unlock')),
    CommandStatus tinyint not null default 0 check(CommandStatus<=6),
    CreatedBy bigint not null references dbo.Users(Id),
    ExpiresUtc datetime2 not null,
    ReceivedUtc datetime2,
    ExecutedUtc datetime2,
    ResultCode varchar(60),
    unique(GroupKey,PrinterId)
);
CREATE TABLE dbo.PrinterEvents (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint not null references dbo.Printers(Id),
    EventCode varchar(60) not null,
    Details nvarchar(512)
);
CREATE TABLE dbo.SoftwarePackages (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    VersionCode varchar(40) not null,
    Component varchar(60) not null,
    PackageHash binary(32) not null,
    Signature varbinary(max) not null,
    PackageRef nvarchar(256) not null,
    unique(Component,VersionCode)
);
CREATE TABLE dbo.Deployments (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PackageId bigint not null references dbo.SoftwarePackages(Id),
    ClientId bigint not null references dbo.Clients(Id),
    AppliedBy bigint not null references dbo.Users(Id),
    ResultCode varchar(60) not null
);

-- ورودی و قرارداد بانکی
CREATE TABLE dbo.DataSources (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Title nvarchar(120) not null,
    Kind varchar(20) not null check(Kind in ('API','Excel','Access','CSV','Manual','Database','BranchDB')),
    SecretRef nvarchar(180),
    Active bit not null default 1,
    unique(BankId,Id)
);
CREATE TABLE dbo.ApiContracts (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    SourceId bigint not null references dbo.DataSources(Id),
    VersionNo int not null,
    Protocol varchar(20) not null,
    DeliveryMode varchar(10) check(DeliveryMode in ('Push','Polling','Hybrid')),
    ConfigJson nvarchar(max) not null check(isjson(ConfigJson)=1),
    SendResults bit not null default 1,
    AllowOffline bit not null default 0,
    PollSeconds int check(PollSeconds>0),
    unique(SourceId,VersionNo),
    unique(SourceId,Id)
);
CREATE TABLE dbo.FieldMappings (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ContractId bigint not null references dbo.ApiContracts(Id),
    Direction char(1) not null check(Direction in ('I','O')),
    ExternalKey nvarchar(200) not null,
    InternalKey varchar(80) not null,
    RuleJson nvarchar(max) check(isjson(RuleJson)=1),
    unique(ContractId,Direction,InternalKey)
);
CREATE TABLE dbo.ImportRuns (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ContractId bigint not null references dbo.ApiContracts(Id),
    SourceReference nvarchar(180),
    Accepted int not null default 0,
    Rejected int not null default 0,
    FinishedUtc datetime2
);
CREATE TABLE dbo.PrintBatches (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    SourceId bigint not null,
    GroupCode nvarchar(100) not null,
    GroupName nvarchar(160) not null,
    Paused bit not null default 0,
    StopOnError bit not null default 1,
    foreign key(BankId,SourceId) references DataSources(BankId,Id),
    unique(SourceId,GroupCode),
    unique(SourceId,Id)
);

-- صف و تاریخچه
CREATE TABLE dbo.PrintOrders (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderKey uniqueidentifier not null default newid() unique,
    BankId bigint not null references dbo.Banks(Id),
    BranchId bigint not null,
    SourceId bigint not null,
    ContractId bigint not null,
    BatchId bigint,
    RequestRef nvarchar(96) not null,
    ItemRef nvarchar(96) not null,
    IssueNo int not null default 0 check(IssueNo>=0),
    OriginalOrderId bigint null references dbo.PrintOrders(Id),
    ReservationRef nvarchar(128),
    ModelId bigint not null,
    CardTypeId bigint not null,
    RequestTypeId bigint not null,
    PriorityId bigint not null,
    Weight int not null,
    FormId bigint not null,
    FrontJobId bigint not null,
    BackJobId bigint,
    PreviewApprovedBy bigint null references dbo.Users(Id),
    CreatedBy bigint null references dbo.Users(Id),
    ScheduledUtc datetime2,
    PrinterId bigint null references dbo.Printers(Id),
    Status tinyint not null default 0 check(Status<=13),
    CurrentStep tinyint not null default 0,
    BankStatus tinyint not null default 10 check(BankStatus<=10),
    EncodeStatus tinyint not null default 0 check(EncodeStatus<=5),
    FrontStatus tinyint not null default 0,
    BackStatus tinyint not null default 0,
    CardOutputStatus tinyint not null default 0 check(CardOutputStatus<=5),
    LastFour char(4) check(LastFour not like '%[^0-9]%'),
    StartDate char(8),
    StartTime char(6),
    EndDate char(8),
    EndTime char(6),
    DurationMs bigint check(DurationMs>=0),
    Stamp rowversion,
    unique(BankId,RequestRef,ItemRef,IssueNo),
    check((IssueNo=0 and OriginalOrderId is null) or (IssueNo>0 and OriginalOrderId is not null)),
    check(Status<>4 or PrinterId is not null),
    foreign key(SourceId,BatchId) references PrintBatches(SourceId,Id),
    foreign key(SourceId,ContractId) references ApiContracts(SourceId,Id),
    foreign key(PrinterId,BranchId) references PrinterBranches(PrinterId,BranchId),
    foreign key(PrinterId,ModelId) references PrinterModels(PrinterId,ModelId),
    foreign key(BankId,BranchId) references Branches(BankId,Id),
    foreign key(BankId,SourceId) references DataSources(BankId,Id),
    foreign key(BankId,ModelId) references CardModels(BankId,Id),
    foreign key(BankId,CardTypeId) references CardTypes(BankId,Id),
    foreign key(BankId,RequestTypeId) references RequestTypes(BankId,Id),
    foreign key(BankId,PriorityId) references Priorities(BankId,Id),
    foreign key(ModelId,FormId) references FormVersions(ModelId,Id),
    foreign key(ModelId,FrontJobId) references EzCadJobs(ModelId,Id),
    foreign key(ModelId,BackJobId) references EzCadJobs(ModelId,Id)
);
CREATE TABLE dbo.PrintOrderData (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id) unique,
    KeyRef nvarchar(200) not null,
    FirstName varbinary(512),
    LastName varbinary(512),
    PanNo varbinary(256),
    ExpDate varbinary(256),
    PartA varbinary(1200),
    PartB varbinary(1200),
    PartC varbinary(1200),
    PartD varbinary(1200),
    OptionalText varbinary(max),
    DynamicFields varbinary(max),
    PurgeAfterUtc datetime2 not null
);
CREATE TABLE dbo.PrintAttempts (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id),
    PrinterId bigint not null references dbo.Printers(Id),
    AttemptKey uniqueidentifier not null default newid() unique,
    BootId uniqueidentifier not null,
    DeadlineUtc datetime2 not null,
    FinishedUtc datetime2,
    Outcome tinyint,
    CurrentStep tinyint not null default 0,
    ErrorCode varchar(60),
    unique(OrderId,Id)
);
CREATE TABLE dbo.PrintStatusHistory (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id),
    AttemptId bigint,
    OldStatus tinyint,
    NewStatus tinyint not null,
    StepCode tinyint not null,
    Actor sysname not null default original_login(),
    foreign key(OrderId,AttemptId) references PrintAttempts(OrderId,Id)
);
CREATE TABLE dbo.PrintTransfers (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id),
    FromPrinterId bigint not null references dbo.Printers(Id),
    ToPrinterId bigint not null references dbo.Printers(Id),
    ActorId bigint not null references dbo.Users(Id),
    Reason nvarchar(300) not null,
    check(FromPrinterId<>ToPrinterId)
);
CREATE TABLE dbo.ReprintRequests (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id),
    RequestedBy bigint not null references dbo.Users(Id),
    Reason nvarchar(300) not null,
    Decision char(1) check(Decision in ('Y','N')),
    ApprovedBy bigint null references dbo.Users(Id),
    DecidedUtc datetime2,
    NewOrderId bigint null references dbo.PrintOrders(Id),
    check((Decision is null and ApprovedBy is null and DecidedUtc is null) or (Decision is not null and ApprovedBy is not null and DecidedUtc is not null)),
    check(NewOrderId is null or (Decision is not null and Decision='Y' and NewOrderId<>OrderId))
);
CREATE TABLE dbo.OperatorReviews (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    AttemptId bigint not null references dbo.PrintAttempts(Id) unique,
    ReviewedBy bigint not null references dbo.Users(Id),
    Resolution varchar(20) not null check(Resolution in ('Completed','Rejected','NotStarted','Unknown')),
    Note nvarchar(500)
);
CREATE TABLE dbo.ErrorCatalog (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Code varchar(60) not null unique,
    Title nvarchar(200) not null,
    Severity tinyint not null check(Severity<=3),
    Guidance nvarchar(max),
    RequiresManager bit not null default 0
);
CREATE TABLE dbo.ErrorLogs (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    PrinterId bigint null references dbo.Printers(Id),
    AttemptId bigint null references dbo.PrintAttempts(Id),
    ErrorId bigint null references dbo.ErrorCatalog(Id),
    DeviceCode varchar(60),
    Details nvarchar(512),
    ResolvedBy bigint null references dbo.Users(Id),
    ResolvedUtc datetime2
);
CREATE TABLE dbo.BankOutbox (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    OrderId bigint not null references dbo.PrintOrders(Id) unique,
    DeliveryKey uniqueidentifier not null default newid() unique,
    NextTryUtc datetime2,
    LeaseUntilUtc datetime2,
    ResponseRef nvarchar(128),
    ConfirmedUtc datetime2
);
CREATE TABLE dbo.ApiTransactions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ContractId bigint not null references dbo.ApiContracts(Id),
    OrderId bigint null references dbo.PrintOrders(Id),
    CorrelationId uniqueidentifier not null,
    Operation varchar(50) not null,
    HttpCode int,
    BankCode varchar(80),
    ElapsedMs int,
    Success bit not null
);

-- نمایش و گزارش
CREATE TABLE dbo.StatusLabels (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    Category varchar(32) not null,
    Code int not null,
    Title nvarchar(100) not null,
    Color char(7) not null default '#425875',
    Icon varchar(60),
    unique(Category,Code)
);
CREATE TABLE dbo.ReportDefinitions (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BankId bigint not null references dbo.Banks(Id),
    Title nvarchar(150) not null,
    LayoutJson nvarchar(max) not null check(isjson(LayoutJson)=1),
    ScheduleCode varchar(20),
    CreatedBy bigint not null references dbo.Users(Id)
);
CREATE TABLE dbo.ReportArchive (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    ReportId bigint not null references dbo.ReportDefinitions(Id),
    FromDate char(8) not null,
    ToDate char(8) not null,
    FileType varchar(8) not null check(FileType in ('xlsx','pdf','csv')),
    EncryptedFile varbinary(max) not null,
    KeyRef nvarchar(200) not null,
    FileHash binary(32) not null,
    CreatedBy bigint null references dbo.Users(Id),
    check(FromDate<=ToDate)
);
CREATE TABLE dbo.StockMovements (
    Id bigint identity primary key,
    CreatedUtc datetime2(3) not null default sysutcdatetime(),
    BranchId bigint not null references dbo.Branches(Id),
    PrinterId bigint null references dbo.Printers(Id),
    OrderId bigint null references dbo.PrintOrders(Id),
    Quantity int not null check(Quantity<>0),
    MovementType varchar(30) not null,
    ActorId bigint not null references dbo.Users(Id)
);
CREATE UNIQUE INDEX UX_Serial ON Printers(SerialNumber) WHERE SerialNumber IS NOT NULL;
CREATE UNIQUE INDEX UX_Dongle ON Printers(DongleSerial) WHERE DongleSerial IS NOT NULL;
CREATE UNIQUE INDEX UX_DefaultJob ON EzCadJobs(ModelId,Side) WHERE IsDefault=1;
CREATE UNIQUE INDEX UX_Reprint ON ReprintRequests(NewOrderId) WHERE NewOrderId IS NOT NULL;
CREATE UNIQUE INDEX UX_ActiveOrder ON PrintAttempts(OrderId) WHERE FinishedUtc IS NULL;
CREATE UNIQUE INDEX UX_ActivePrinter ON PrintAttempts(PrinterId) WHERE FinishedUtc IS NULL;
CREATE INDEX IX_Queue ON PrintOrders(Status,Weight DESC,Id) INCLUDE(PrinterId,ScheduledUtc,ModelId,BranchId,BatchId);
CREATE INDEX IX_Trace ON PrintStatusHistory(OrderId,Id);
CREATE INDEX IX_Report ON PrintOrders(BankId,BranchId,StartDate,Status);
CREATE INDEX IX_Commands ON PrinterCommands(PrinterId,CommandStatus,Id);
CREATE INDEX IX_Send ON BankOutbox(NextTryUtc) WHERE ConfirmedUtc IS NULL;
CREATE INDEX IX_Retention ON PrintOrderData(PurgeAfterUtc);
CREATE INDEX IX_Audit ON AuditLogs(CreatedUtc,UserId);
CREATE ROLE SoumaWeb;
CREATE ROLE SoumaDevice;
CREATE ROLE SoumaBank;
CREATE ROLE SoumaReport;
INSERT Roles(Code,Title,BuiltIn) VALUES('SuperAdmin',N'مدیر سوما',1),('Support',N'پشتیبان سوما',1),('BankAdmin',N'مدیر بانک',1),('Operator',N'اپراتور',1);
INSERT Permissions(Code,Delegable) VALUES('ManageAPI',0),('ManageJobs',0),('ManageForms',0),('ManageModels',0),('ManageUsers',0),('ManageLicense',0),('LockDevice',0),('ApproveReprint',0),('Print',1),('Review',1),('Reports',1),('Export',1),('ManageAccess',0),('ManageDevices',0);
INSERT RolePermissions(RoleId,PermissionId)
SELECT r.Id,p.Id FROM Roles r CROSS JOIN Permissions p
WHERE r.Code='SuperAdmin' OR r.Code='Support' AND p.Code IN ('ManageJobs','LockDevice','ManageDevices')
OR r.Code='BankAdmin' AND p.Code IN ('ManageUsers','ManageAccess','Print','Review','Reports','ApproveReprint','LockDevice','Export')
OR r.Code='Operator' AND p.Code IN ('Print','Review');
INSERT StatusLabels(Category,Code,Title) VALUES
('Print',0,N'جدید'),
('Print',1,N'آماده'),
('Print',2,N'در صف'),
('Print',3,N'تخصیص یافته'),
('Print',4,N'در حال چاپ'),
('Print',5,N'تکمیل'),
('Print',6,N'خطا'),
('Print',7,N'اتمام مهلت'),
('Print',8,N'نیازمند بررسی'),
('Print',9,N'معیوب'),
('Print',10,N'لغو'),
('Print',11,N'درخواست چاپ مجدد'),
('Print',12,N'تأیید چاپ مجدد'),
('Print',13,N'انتقال'),
('Bank',0,N'منتظر'),
('Bank',1,N'بررسی اتصال'),
('Bank',2,N'متصل'),
('Bank',3,N'ارسال'),
('Bank',4,N'تأیید'),
('Bank',5,N'رد'),
('Bank',6,N'قطعی'),
('Bank',7,N'تلاش مجدد'),
('Bank',8,N'اتمام مهلت'),
('Bank',9,N'بررسی'),
('Bank',10,N'غیرضروری'),
('Step',0,N'آماده'),
('Step',10,N'کنترل دستگاه'),
('Step',20,N'کارت کش'),
('Step',30,N'انکودر'),
('Step',40,N'بررسی'),
('Step',50,N'روی کارت'),
('Step',60,N'برگرداندن'),
('Step',70,N'پشت کارت'),
('Step',80,N'خروج'),
('Step',90,N'رد کارت'),
('Step',100,N'پایان'),
('Queue',0,N'متوقف'),
('Queue',1,N'فعال'),
('Queue',2,N'انتظار'),
('Queue',3,N'چاپ'),
('Queue',4,N'در حال توقف'),
('Queue',5,N'مکث'),
('Queue',6,N'خطا'),
('Queue',7,N'انتظار تأیید'),
('Queue',8,N'قطعی'),
('Encode',0,N'منتظر'),
('Encode',1,N'در حال اجرا'),
('Encode',2,N'موفق'),
('Encode',3,N'خطا'),
('Encode',4,N'نامشخص'),
('Encode',5,N'غیرضروری'),
('Output',0,N'نامشخص'),
('Output',1,N'داخل دستگاه'),
('Output',2,N'خروجی'),
('Output',3,N'مخزن معیوب'),
('Output',4,N'گیرکرده'),
('Output',5,N'خروج دستی');
GO
CREATE OR ALTER FUNCTION dbo.Shamsi(@utc datetime2)
RETURNS char(8)
AS BEGIN
 RETURN FORMAT(@utc AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time','yyyyMMdd','fa-IR');
END
GO
CREATE OR ALTER FUNCTION dbo.LocalClock(@utc datetime2)
RETURNS char(6)
AS BEGIN
 RETURN REPLACE(CONVERT(char(8),CAST(@utc AT TIME ZONE 'UTC' AT TIME ZONE 'Iran Standard Time' AS time),108),':','');
END
GO
CREATE OR ALTER TRIGGER dbo.OrderGuard ON dbo.PrintOrders AFTER INSERT,UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM inserted i JOIN EzCadJobs f ON f.Id=i.FrontJobId LEFT JOIN EzCadJobs b ON b.Id=i.BackJobId
 WHERE f.Side<>'F' OR b.Side<>'B') THROW 51001,'Wrong template side',1;
 IF EXISTS(SELECT 1 FROM inserted i JOIN deleted d ON d.Id=i.Id
 WHERE d.FrontJobId<>i.FrontJobId OR ISNULL(d.BackJobId,0)<>ISNULL(i.BackJobId,0) OR d.FormId<>i.FormId OR d.ContractId<>i.ContractId
 OR d.Status=5 AND i.Status<>5) THROW 51002,'Immutable order snapshot',1;
 INSERT PrintStatusHistory(OrderId,OldStatus,NewStatus,StepCode)
 SELECT i.Id,d.Status,i.Status,i.CurrentStep FROM inserted i LEFT JOIN deleted d ON d.Id=i.Id
 WHERE d.Id IS NULL OR d.Status<>i.Status OR d.CurrentStep<>i.CurrentStep;
END
GO
CREATE OR ALTER TRIGGER dbo.JobGuard ON dbo.EzCadJobs AFTER UPDATE AS
BEGIN
 IF UPDATE(Ciphertext) OR UPDATE(FileHash) OR UPDATE(KeyRef) OR UPDATE(Side) OR UPDATE(ModelId) OR UPDATE(VersionNo)
 THROW 51003,'Create a new job version',1;
END
GO
CREATE OR ALTER TRIGGER dbo.FormGuard ON dbo.FormFields AFTER INSERT,UPDATE,DELETE AS
BEGIN
 IF EXISTS(SELECT 1 FROM FormVersions f WHERE f.Published=1 AND f.Id IN (SELECT FormId FROM inserted UNION SELECT FormId FROM deleted))
 THROW 51004,'Published form is frozen',1;
END
GO
CREATE OR ALTER TRIGGER dbo.FreezeForm ON dbo.FormVersions AFTER UPDATE AS
BEGIN
 IF EXISTS(SELECT 1 FROM deleted WHERE Published=1) THROW 51005,'Create a new form version',1;
END
GO
CREATE OR ALTER TRIGGER dbo.AuditGuard ON dbo.AuditLogs INSTEAD OF DELETE,UPDATE AS
 THROW 51006,'Append only',1;
GO
CREATE OR ALTER VIEW dbo.PrintSummary AS
SELECT BankId,BranchId,PrinterId,BatchId,ModelId,StartDate,Status,BankStatus,COUNT_BIG(*) AS Cards,AVG(CAST(DurationMs AS float)) AS AvgMs
FROM dbo.PrintOrders GROUP BY BankId,BranchId,PrinterId,BatchId,ModelId,StartDate,Status,BankStatus;
GO
GRANT SELECT ON dbo.PrintSummary TO SoumaReport;
COMMIT;
GO
