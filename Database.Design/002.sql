SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;
BEGIN TRAN;
GO
-- Only the registered SQL identity may act for this printer.
CREATE OR ALTER PROC dbo.CheckDeviceIdentity @Printer bigint AS
BEGIN
 IF NOT EXISTS(SELECT 1 FROM Printers p JOIN Clients c ON p.ClientId=c.Id
 WHERE p.Id=@Printer AND c.ServicePrincipal=ORIGINAL_LOGIN() AND c.Active=1)
 THROW 51100,'Device identity mismatch',1;
END
GO
CREATE OR ALTER PROC dbo.RestartDevice @Printer bigint AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 BEGIN TRAN;
 DECLARE @boot uniqueidentifier=NEWID(),@now datetime2=SYSUTCDATETIME();
 UPDATE PrinterStatus SET BootId=@boot,Running=0,DeviceReady=0,LicenseValid=0,HeartbeatUtc=@now,QueueStatus=0 WHERE PrinterId=@Printer;
 IF @@ROWCOUNT=0 THROW 51101,'Missing device state',1;
 UPDATE PrinterCommands SET CommandStatus=5 WHERE PrinterId=@Printer AND CommandStatus IN(0,1,2);
 UPDATE PrintAttempts SET Outcome=8,FinishedUtc=@now,ErrorCode='Restart' WHERE PrinterId=@Printer AND FinishedUtc IS NULL;
 UPDATE PrintOrders SET Status=8 WHERE PrinterId=@Printer AND Status=4;
 IF EXISTS(SELECT 1 FROM PrintOrders WHERE PrinterId=@Printer AND Status IN(6,7,8))
 UPDATE PrinterStatus SET QueueStatus=7 WHERE PrinterId=@Printer;
 INSERT PrinterEvents(PrinterId,EventCode) VALUES(@Printer,'Restart');
 COMMIT;
 SELECT @boot BootId;
END
GO
CREATE OR ALTER PROC dbo.ClaimNext @Printer bigint,@Boot uniqueidentifier AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 BEGIN TRAN;
 DECLARE @order bigint,@seconds int,@now datetime2(3)=SYSUTCDATETIME(),@key uniqueidentifier=NEWID(),@duplex bit;
 SELECT @seconds=p.TimeoutSeconds,@duplex=p.Duplex
 FROM PrinterStatus s WITH(UPDLOCK,HOLDLOCK) JOIN Printers p ON p.Id=s.PrinterId
 WHERE s.PrinterId=@Printer AND s.BootId=@Boot AND s.DeviceReady=1 AND s.LicenseValid=1
 AND s.HeartbeatUtc>DATEADD(second,-30,@now) AND s.Running=1 AND p.Locked=0 AND p.Active=1;
 IF @seconds IS NULL OR EXISTS(SELECT 1 FROM PrintOrders WHERE PrinterId=@Printer AND Status IN (4,6,7,8))
 OR EXISTS(SELECT 1 FROM PrinterCommands WHERE PrinterId=@Printer AND CommandStatus IN(0,1,2) AND CommandType IN('Stop','Pause','Lock'))
 BEGIN COMMIT; RETURN; END;
 SELECT TOP(1) @order=o.Id FROM PrintOrders o WITH(UPDLOCK,READPAST,READCOMMITTEDLOCK)
 JOIN Banks b ON o.BankId=b.Id AND b.Active=1
 JOIN DataSources ds ON ds.Id=o.SourceId AND ds.Active=1
 JOIN CardModels m ON o.ModelId=m.Id AND m.Active=1
 JOIN FormVersions v ON v.Id=o.FormId AND v.Published=1
 JOIN EzCadJobs f ON f.Id=o.FrontJobId AND f.Active=1
 LEFT JOIN EzCadJobs j ON j.Id=o.BackJobId
 LEFT JOIN PrintBatches g ON g.Id=o.BatchId
 WHERE o.Status=2 AND (o.PrinterId IS NULL OR o.PrinterId=@Printer)
 AND (o.ScheduledUtc IS NULL OR o.ScheduledUtc<=@now) AND ISNULL(g.Paused,0)=0
 AND (m.PreviewMode<>2 OR o.PreviewApprovedBy IS NOT NULL)
 AND (o.BackJobId IS NULL OR (@duplex=1 AND j.Active=1))
 AND EXISTS(SELECT 1 FROM PrinterBranches WHERE PrinterId=@Printer AND BranchId=o.BranchId)
 AND EXISTS(SELECT 1 FROM PrinterModels WHERE PrinterId=@Printer AND ModelId=o.ModelId)
 AND (o.IssueNo=0 OR EXISTS(SELECT 1 FROM ReprintRequests r WHERE r.NewOrderId=o.Id AND r.OrderId=o.OriginalOrderId AND r.Decision='Y'))
 ORDER BY o.Weight DESC,o.Id;
 IF @order IS NOT NULL
 BEGIN
  UPDATE PrintOrders SET Status=4,PrinterId=@Printer,StartDate=dbo.Shamsi(@now),StartTime=dbo.LocalClock(@now),CurrentStep=10 WHERE Id=@order;
  INSERT PrintAttempts(OrderId,PrinterId,AttemptKey,BootId,DeadlineUtc,CurrentStep)
  VALUES(@order,@Printer,@key,@Boot,DATEADD(second,@seconds,@now),10);
  UPDATE PrinterStatus SET QueueStatus=3,CurrentStep=10 WHERE PrinterId=@Printer;
 END
 ELSE UPDATE PrinterStatus SET QueueStatus=2 WHERE PrinterId=@Printer;
 COMMIT;
 SELECT Id,FrontJobId,BackJobId,@key AttemptKey FROM PrintOrders WHERE Id=@order;
END
GO
CREATE OR ALTER PROC dbo.RecordStep @Printer bigint,@Boot uniqueidentifier,@Attempt uniqueidentifier,
 @Step tinyint,@Outcome tinyint=NULL,@Encode tinyint=NULL,@Front tinyint=NULL,@Back tinyint=NULL,@Output tinyint=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 IF @Step IS NULL OR @Step NOT IN(10,20,30,40,50,60,70,80,90,100) OR @Outcome NOT IN(5,6,7,8,9)
 THROW 51102,'Invalid step or result',1;
 BEGIN TRAN;
 DECLARE @o bigint,@now datetime2(3)=SYSUTCDATETIME(),@deadline datetime2,@start datetime2,@run bit;
 SELECT @run=Running FROM PrinterStatus WITH(UPDLOCK,HOLDLOCK) WHERE PrinterId=@Printer AND BootId=@Boot;
 SELECT @o=OrderId,@deadline=DeadlineUtc,@start=CreatedUtc FROM PrintAttempts WITH(UPDLOCK)
 WHERE PrinterId=@Printer AND BootId=@Boot AND AttemptKey=@Attempt AND FinishedUtc IS NULL;
 IF @run IS NULL OR @o IS NULL THROW 51103,'Stale session or attempt',1;
 IF @now>=@deadline SET @Outcome=7;
 IF @Outcome=5 AND (@Step<>100 OR ISNULL(@Output,0)<>2 OR ISNULL(@Front,0)<>2 OR ISNULL(@Encode,0) NOT IN(2,5)
 OR (ISNULL(@Back,0)<>2 AND EXISTS(SELECT 1 FROM PrintOrders WHERE Id=@o AND BackJobId IS NOT NULL)))
 THROW 51104,'Incomplete success confirmation',1;
 UPDATE PrintAttempts SET CurrentStep=@Step,Outcome=@Outcome,FinishedUtc=IIF(@Outcome IS NULL,NULL,@now) WHERE AttemptKey=@Attempt;
 UPDATE PrintOrders SET Status=COALESCE(@Outcome,4),CurrentStep=@Step,
 EncodeStatus=COALESCE(@Encode,EncodeStatus),FrontStatus=COALESCE(@Front,FrontStatus),
 BackStatus=COALESCE(@Back,BackStatus),CardOutputStatus=COALESCE(@Output,CardOutputStatus),
 EndDate=IIF(@Outcome IS NULL,NULL,dbo.Shamsi(@now)),EndTime=IIF(@Outcome IS NULL,NULL,dbo.LocalClock(@now)),
 DurationMs=IIF(@Outcome IS NULL,NULL,DATEDIFF_BIG(millisecond,@start,@now))
 WHERE Id=@o AND Status=4;
 IF @@ROWCOUNT<>1 THROW 51105,'Order not in progress',1;
 UPDATE PrinterStatus SET CurrentStep=@Step,Running=IIF(@Outcome IN(6,7,8,9),0,Running),
 QueueStatus=CASE WHEN @Outcome IS NULL THEN IIF(@run=1,3,4) WHEN @Outcome=5 THEN IIF(@run=1,1,0) ELSE 7 END WHERE PrinterId=@Printer;
 IF @Outcome=5
 BEGIN
  UPDATE o SET BankStatus=IIF(c.SendResults=1,0,10) FROM PrintOrders o JOIN ApiContracts c ON o.ContractId=c.Id WHERE o.Id=@o;
  INSERT BankOutbox(OrderId,NextTryUtc) SELECT Id,@now FROM PrintOrders WHERE Id=@o AND BankStatus=0;
 END
 COMMIT;
END
GO
CREATE OR ALTER PROC dbo.Heartbeat @Printer bigint,@Boot uniqueidentifier,@Ready bit,@Valid bit AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.CheckDeviceIdentity @Printer;
 UPDATE PrinterStatus SET HeartbeatUtc=SYSUTCDATETIME(),DeviceReady=@Ready,LicenseValid=@Valid
 WHERE PrinterId=@Printer AND BootId=@Boot;
 IF @@ROWCOUNT<>1 THROW 51106,'Restart required',1;
END
GO
GRANT EXECUTE ON dbo.RestartDevice TO SoumaDevice;
GRANT EXECUTE ON dbo.Heartbeat TO SoumaDevice;
GRANT EXECUTE ON dbo.ClaimNext TO SoumaDevice;
GRANT EXECUTE ON dbo.RecordStep TO SoumaDevice;
COMMIT;
GO
