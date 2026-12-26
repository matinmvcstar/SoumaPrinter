SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
BEGIN TRAN;
GO
-- Authenticated web backend supplies the actor. Never accept Actor from browser input.
CREATE OR ALTER PROC dbo.QueueControl @Actor bigint,@Printer bigint,@Command varchar(25),@GroupKey uniqueidentifier AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 IF @Command NOT IN ('Start','Stop','Pause','Resume','Lock','Unlock') THROW 51200,'Invalid command',1;
 BEGIN TRAN;
 DECLARE @boot uniqueidentifier;
 SELECT @boot=BootId FROM PrinterStatus WITH(UPDLOCK,HOLDLOCK) WHERE PrinterId=@Printer;
 IF @boot IS NULL THROW 51201,'Unknown printer',1;
 IF NOT EXISTS(
 SELECT 1 FROM Users u JOIN UserRoles ur ON u.Id=ur.UserId JOIN Roles r ON r.Id=ur.RoleId
 JOIN RolePermissions rp ON rp.RoleId=r.Id JOIN Permissions a ON a.Id=rp.PermissionId
 WHERE u.Id=@Actor AND u.Active=1 AND (u.LockUntil IS NULL OR u.LockUntil<=SYSUTCDATETIME())
 AND a.Code=IIF(@Command IN ('Lock','Unlock'),'LockDevice','Print')
 AND ((r.BuiltIn=1 AND r.Code IN ('SuperAdmin','Support')) OR
 (EXISTS(SELECT 1 FROM PrinterBranches WHERE PrinterId=@Printer) AND NOT EXISTS(
 SELECT 1 FROM PrinterBranches pb JOIN Branches b ON b.Id=pb.BranchId WHERE pb.PrinterId=@Printer AND
 (r.BankId<>b.BankId OR NOT EXISTS(SELECT 1 FROM UserBanks ub WHERE ub.UserId=u.Id AND ub.BankId=b.BankId))))))
 THROW 51202,'Denied',1;
 IF EXISTS(SELECT 1 FROM PrinterCommands WHERE PrinterId=@Printer AND GroupKey=@GroupKey)
 BEGIN COMMIT; RETURN; END;
 UPDATE PrinterCommands SET CommandStatus=6 WHERE PrinterId=@Printer AND CommandStatus=0 AND
 ((@Command IN('Stop','Pause','Lock') AND CommandType IN('Start','Resume')) OR (@Command='Lock' AND CommandType='Unlock'));
 IF @Command IN('Stop','Pause','Lock')
 UPDATE PrinterStatus SET Running=0,QueueStatus=IIF(QueueStatus=3,4,IIF(QueueStatus=7,7,0)) WHERE PrinterId=@Printer;
 IF @Command='Lock' UPDATE Printers SET Locked=1 WHERE Id=@Printer;
 INSERT PrinterCommands(GroupKey,PrinterId,BootId,CommandType,CreatedBy,ExpiresUtc)
 VALUES(@GroupKey,@Printer,@boot,@Command,@Actor,DATEADD(second,30,SYSUTCDATETIME()));
 INSERT AuditLogs(UserId,ActionCode,EntityName,EntityKey,Succeeded,CorrelationId) VALUES(@Actor,@Command,'Printers',@Printer,1,@GroupKey);
 COMMIT;
END
GO
-- Service acknowledges only after device-side checks. Lock remains effective on failure.
CREATE OR ALTER PROC dbo.ApplyControl @Printer bigint,@Boot uniqueidentifier,@Id bigint,@Accepted bit AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 BEGIN TRAN;
 DECLARE @cmd varchar(25),@ready bit,@state tinyint;
 SELECT @state=QueueStatus,@ready=IIF(LicenseValid=1 AND DeviceReady=1 AND HeartbeatUtc>DATEADD(second,-30,SYSUTCDATETIME()),1,0)
 FROM PrinterStatus WITH(UPDLOCK,HOLDLOCK) WHERE PrinterId=@Printer AND BootId=@Boot;
 UPDATE PrinterCommands SET CommandStatus=5 WHERE PrinterId=@Printer AND CommandStatus=0 AND ExpiresUtc<=SYSUTCDATETIME();
 SELECT TOP(1) @cmd=IIF(Id=@Id,CommandType,NULL) FROM PrinterCommands WHERE PrinterId=@Printer AND BootId=@Boot AND CommandStatus=0 ORDER BY Id;
 IF @cmd IS NULL OR @state IS NULL BEGIN COMMIT; RETURN; END;
 IF @cmd IN ('Start','Resume') AND (@ready=0 OR @state=7 OR EXISTS(SELECT 1 FROM Printers WHERE Id=@Printer AND (Locked=1 OR Active=0))
 OR EXISTS(SELECT 1 FROM PrintOrders WHERE PrinterId=@Printer AND Status IN(4,6,7,8))) SET @Accepted=0;
 IF @Accepted=1 AND @cmd IN('Start','Resume') UPDATE PrinterStatus SET Running=1,QueueStatus=1 WHERE PrinterId=@Printer;
 IF @Accepted=1 AND @cmd='Unlock' UPDATE Printers SET Locked=0 WHERE Id=@Printer;
 UPDATE PrinterCommands SET CommandStatus=IIF(@Accepted=1,3,4),ExecutedUtc=SYSUTCDATETIME() WHERE Id=@Id;
 COMMIT;
END
GO
CREATE OR ALTER VIEW dbo.PendingControls AS
 SELECT q.Id,q.PrinterId,q.BootId,q.CommandType,q.ExpiresUtc
 FROM PrinterCommands q JOIN Printers p ON p.Id=q.PrinterId JOIN Clients c ON c.Id=p.ClientId
 WHERE c.ServicePrincipal=ORIGINAL_LOGIN() AND c.Active=1 AND q.CommandStatus=0;
GO
GRANT SELECT ON dbo.PendingControls TO SoumaDevice;
GRANT EXECUTE ON dbo.QueueControl TO SoumaWeb;
GRANT EXECUTE ON dbo.ApplyControl TO SoumaDevice;
COMMIT;
GO
