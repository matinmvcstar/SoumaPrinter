SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
BEGIN TRAN;
GO
-- Call from a supervisory loop independent of the blocking driver call.
CREATE OR ALTER PROC dbo.CheckTimeout @Printer bigint AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 BEGIN TRAN;
 DECLARE @boot uniqueidentifier,@attempt uniqueidentifier,@step tinyint;
 SELECT @boot=BootId FROM PrinterStatus WITH(UPDLOCK,HOLDLOCK) WHERE PrinterId=@Printer;
 SELECT @attempt=AttemptKey,@step=CurrentStep FROM PrintAttempts
 WHERE PrinterId=@Printer AND BootId=@boot AND FinishedUtc IS NULL AND DeadlineUtc<=SYSUTCDATETIME();
 IF @attempt IS NOT NULL
 BEGIN
  EXEC dbo.RecordStep @Printer,@boot,@attempt,@step,7;
  INSERT PrinterEvents(PrinterId,EventCode) VALUES(@Printer,'Timeout');
 END
 COMMIT;
END
GO
GRANT EXECUTE ON dbo.CheckTimeout TO SoumaDevice;
GO
CREATE OR ALTER TRIGGER dbo.ContractGuard ON dbo.ApiContracts AFTER UPDATE AS
BEGIN
 IF EXISTS(SELECT 1 FROM deleted d JOIN PrintOrders o ON o.ContractId=d.Id)
 THROW 51205,'Create a new contract version',1;
END
GO
CREATE OR ALTER TRIGGER dbo.MappingGuard ON dbo.FieldMappings AFTER INSERT,UPDATE,DELETE AS
BEGIN
 IF EXISTS(SELECT 1 FROM PrintOrders WHERE ContractId IN (SELECT ContractId FROM inserted UNION SELECT ContractId FROM deleted))
 THROW 51206,'Create a new mapping version',1;
END
GO
CREATE OR ALTER VIEW dbo.CardTimeline AS
SELECT o.BankId,o.BranchId,o.OrderKey,h.Id,h.OrderId,h.OldStatus,h.NewStatus,h.StepCode,h.Actor,
 dbo.Shamsi(h.CreatedUtc) EventDate,dbo.LocalClock(h.CreatedUtc) EventTime,h.CreatedUtc
FROM dbo.PrintStatusHistory h JOIN dbo.PrintOrders o ON h.OrderId=o.Id;
GO
CREATE OR ALTER VIEW dbo.DeviceDashboard AS
SELECT p.Id,p.Code,p.Title,p.Locked,p.Active,s.QueueStatus,s.CurrentStep,s.Running,s.DeviceReady,s.LicenseValid,s.HeartbeatUtc,
 CAST(IIF(s.HeartbeatUtc>DATEADD(second,-30,SYSUTCDATETIME()),1,0) AS bit) AS IsOnline,
 a.OrderId,a.DeadlineUtc
FROM dbo.Printers p LEFT JOIN dbo.PrinterStatus s ON s.PrinterId=p.Id
LEFT JOIN dbo.PrintAttempts a ON a.PrinterId=p.Id AND a.FinishedUtc IS NULL;
GO
COMMIT;
GO
