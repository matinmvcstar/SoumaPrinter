IF DB_ID('SoumaPrinterPilot') IS NULL CREATE DATABASE SoumaPrinterPilot
GO
USE SoumaPrinterPilot
GO
IF OBJECT_ID('dbo.Printers') IS NULL
BEGIN
 CREATE TABLE Printers(Id int primary key, Running bit default 0, Beat datetime2, Boot uniqueidentifier)
 INSERT Printers(Id) VALUES(1),(2)
 CREATE TABLE Commands(Id bigint identity primary key, PrinterId int references Printers, Run bit, Applied bit, Created datetime2 default sysutcdatetime())
 CREATE TABLE Incoming(Id int identity primary key, Imported bit default 0)
 CREATE TABLE PrintOrders(Id int primary key references Incoming, PrinterId int references Printers, Status int default 2, StartDate char(8),StartTime char(6),EndDate char(8),EndTime char(6))
 CREATE TABLE History(Id bigint identity primary key, OrderId int, Status int, Created datetime2 default sysutcdatetime())
END
GO
CREATE OR ALTER PROC dbo.Tick @p int,@boot uniqueidentifier,@init bit,@day char(8),@clock char(6),@finish int
AS
BEGIN
 SET NOCOUNT ON
 SET XACT_ABORT ON
 BEGIN TRAN
 DECLARE @old uniqueidentifier,@cmd bigint,@run bit,@id int
 SELECT @old=Boot,@run=Running FROM Printers WITH(UPDLOCK,HOLDLOCK) WHERE Id=@p
 IF @init=1
 BEGIN
  UPDATE Commands SET Applied=0 WHERE PrinterId=@p AND Applied IS NULL
  UPDATE PrintOrders SET Status=8 OUTPUT inserted.Id,8 INTO History(OrderId,Status) WHERE PrinterId=@p AND Status=4
  SET @run=0
 END
 ELSE IF @old IS NULL OR @old<>@boot THROW 51000,'Session changed',1;
 ELSE
 BEGIN
  SELECT TOP 1 @cmd=Id,@run=Run FROM Commands WHERE PrinterId=@p AND Applied IS NULL ORDER BY Id DESC
  UPDATE Commands SET Applied=IIF(Id=@cmd,1,0) WHERE PrinterId=@p AND Applied IS NULL AND Id<=@cmd
  IF @finish>0
   UPDATE PrintOrders SET Status=5,EndDate=@day,EndTime=@clock OUTPUT inserted.Id,5 INTO History(OrderId,Status) WHERE Id=@finish AND PrinterId=@p AND Status=4
  IF EXISTS(SELECT 1 FROM PrintOrders WHERE PrinterId=@p AND Status=8) SET @run=0
  IF @run=1 AND NOT EXISTS(SELECT 1 FROM PrintOrders WHERE PrinterId=@p AND Status=4)
  BEGIN
   SELECT TOP 1 @id=Id FROM PrintOrders WITH(UPDLOCK,READPAST,ROWLOCK) WHERE Status=2 ORDER BY Id
   UPDATE PrintOrders SET PrinterId=@p,Status=4,StartDate=@day,StartTime=@clock OUTPUT inserted.Id,4 INTO History(OrderId,Status) WHERE Id=@id
  END
 END
 UPDATE Printers SET Running=@run,Boot=@boot,Beat=sysutcdatetime() WHERE Id=@p
 COMMIT
 SELECT ISNULL(@id,0) AS Value
END
GO
CREATE OR ALTER PROC dbo.ImportDemo AS
BEGIN
 SET XACT_ABORT ON
 BEGIN TRAN
 DECLARE @ids TABLE(Id int)
 UPDATE Incoming SET Imported=1 OUTPUT inserted.Id INTO @ids WHERE Imported=0
 INSERT PrintOrders(Id) SELECT Id FROM @ids
 INSERT History(OrderId,Status) SELECT Id,2 FROM @ids
 COMMIT
END
GO
