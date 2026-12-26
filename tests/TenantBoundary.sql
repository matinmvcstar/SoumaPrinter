SET NOCOUNT ON;
SET XACT_ABORT OFF;
IF DB_NAME()<>'SoumaPrinterAbpDev' THROW 51000,'Development only',1;
BEGIN TRY
 BEGIN TRAN;
 DECLARE @a uniqueidentifier=NEWID(),@b uniqueidentifier=NEWID(),@client uniqueidentifier=NEWID(),@printer uniqueidentifier=NEWID();
 INSERT AbpTenants(Id,Name,NormalizedName,EntityVersion,ExtraProperties,ConcurrencyStamp,CreationTime,IsDeleted)
 VALUES(@a,'fixtureA','FIXTUREA',0,'{}','x',GETUTCDATE(),0),(@b,'fixtureB','FIXTUREB',0,'{}','y',GETUTCDATE(),0);
 INSERT Clients(Id,TenantId,CreatedUtc,ClientGuid,MachineName,ServicePrincipal,Active) VALUES(@client,@b,GETUTCDATE(),NEWID(),'test','test',1);
 INSERT Printers(Id,TenantId,CreatedUtc,ClientId,Code,Title,HardwareModel,Active,Duplex,Locked,TimeoutSeconds)
 VALUES(@printer,@b,GETUTCDATE(),@client,'test','test','sim',1,1,1,60);
 DECLARE @r uniqueidentifier=NEWID();
 INSERT Regions(Id,TenantId,CreatedUtc,Code,Title) VALUES(@r,@a,GETUTCDATE(),'1','1');
 DECLARE @h uniqueidentifier=NEWID();
 INSERT Branches(Id,TenantId,CreatedUtc,RegionId,Code,Title) VALUES(@h,@a,GETUTCDATE(),@r,'1','1');
 DECLARE @m uniqueidentifier=NEWID();
 INSERT CardModels(Id,TenantId,CreatedUtc,Code,Title,Active,PreviewMode) VALUES(@m,@a,GETUTCDATE(),'1','1',1,0);
 DECLARE @t uniqueidentifier=NEWID();
 INSERT CardTypes(Id,TenantId,CreatedUtc,Code,Title) VALUES(@t,@a,GETUTCDATE(),'1','1');
 DECLARE @q uniqueidentifier=NEWID();
 INSERT RequestTypes(Id,TenantId,CreatedUtc,Code,Title) VALUES(@q,@a,GETUTCDATE(),'1','1');
 DECLARE @w uniqueidentifier=NEWID();
 INSERT Priorities(Id,TenantId,CreatedUtc,Code,Title,Weight) VALUES(@w,@a,GETUTCDATE(),'1','1',1);
 DECLARE @s uniqueidentifier=NEWID();
 INSERT DataSources(Id,TenantId,CreatedUtc,Title,Kind,Active) VALUES(@s,@a,GETUTCDATE(),'1','API',1);
 DECLARE @v uniqueidentifier=NEWID();
 INSERT ApiContracts(Id,TenantId,CreatedUtc,SourceId,VersionNo,Protocol,ConfigJson,SendResults,AllowOffline) VALUES(@v,@a,GETUTCDATE(),@s,1,'Mock','{}',1,0);
 DECLARE @f uniqueidentifier=NEWID();
 INSERT FormVersions(Id,TenantId,CreatedUtc,ModelId,VersionNo,LayoutJson,CreatedBy,Published) VALUES(@f,@a,GETUTCDATE(),@m,1,'{}',NEWID(),1);
 DECLARE @j uniqueidentifier=NEWID();
 INSERT EzCadJobs(Id,TenantId,CreatedUtc,ModelId,JobCode,Title,Side,VersionNo,FileName,Ciphertext,KeyRef,FileHash,CreatedBy,Active,IsDefault) VALUES(@j,@a,GETUTCDATE(),@m,'J','J','F',1,'test.ezd',0x01,'fake',0x02,NEWID(),1,1);
 DECLARE @o uniqueidentifier=NEWID();
 INSERT PrintOrders(Id,TenantId,CreatedUtc,OrderKey,BranchId,SourceId,ContractId,ModelId,CardTypeId,RequestTypeId,PriorityId,FormId,FrontJobId,EncodeStatus,FrontStatus,BackStatus,CardOutputStatus,RequestRef,ItemRef,Status,BankStatus,CurrentStep,Weight,IssueNo) VALUES(@o,@a,GETUTCDATE(),NEWID(),@h,@s,@v,@m,@t,@q,@w,@f,@j,0,0,0,0,'test','1',2,0,0,1,0);
 BEGIN TRY
  UPDATE PrintOrders SET PrinterId=@printer WHERE Id=@o;
  THROW 51001,'Cross tenant update was accepted',1;
 END TRY
 BEGIN CATCH
  IF ERROR_NUMBER()<>547 OR ERROR_MESSAGE() NOT LIKE '%FK_PrintOrders_Printers_TenantId_PrinterId%' THROW;
 END CATCH;
 DECLARE @deviceA uniqueidentifier=NEWID(),@deviceB uniqueidentifier=NEWID(),@ca uniqueidentifier=NEWID(),@cb uniqueidentifier=NEWID(),@boot uniqueidentifier=NEWID(),@groupId uniqueidentifier=NEWID();
 INSERT Clients(Id,TenantId,CreatedUtc,ClientGuid,MachineName,ServicePrincipal,Active)
 VALUES(@ca,@a,GETUTCDATE(),NEWID(),'test1','test1',1),(@cb,@a,GETUTCDATE(),NEWID(),'test2','test2',1);
 INSERT Printers(Id,TenantId,CreatedUtc,ClientId,Code,Title,HardwareModel,Active,Duplex,Locked,TimeoutSeconds)
 VALUES(@deviceA,@a,GETUTCDATE(),@ca,'A','A','sim',1,1,1,60),(@deviceB,@a,GETUTCDATE(),@cb,'B','B','sim',1,1,1,60);
 INSERT PrinterCommands(Id,TenantId,CreatedUtc,CommandKey,GroupKey,PrinterId,BootId,CommandType,CommandStatus,CreatedBy,ExpiresUtc)
 SELECT NEWID(),@a,GETUTCDATE(),NEWID(),g,p,@boot,cmd,0,NEWID(),DATEADD(second,30,GETUTCDATE())
 FROM (VALUES (@groupId,@deviceA,'Start'),(@groupId,@deviceB,'Start'),(NEWID(),@deviceA,'Stop')) commands(g,p,cmd);
 INSERT PrintAttempts(Id,TenantId,CreatedUtc,OrderId,PrinterId,AttemptKey,BootId,DeadlineUtc,FinishedUtc,CurrentStep)
 VALUES(NEWID(),@a,GETUTCDATE(),@o,@deviceA,NEWID(),@boot,DATEADD(second,60,GETUTCDATE()),GETUTCDATE(),10),
 (NEWID(),@a,GETUTCDATE(),@o,@deviceA,NEWID(),@boot,DATEADD(second,60,GETUTCDATE()),NULL,10);
 BEGIN TRY
  INSERT PrintAttempts(Id,TenantId,CreatedUtc,OrderId,PrinterId,AttemptKey,BootId,DeadlineUtc,CurrentStep)
  VALUES(NEWID(),@a,GETUTCDATE(),@o,@deviceB,NEWID(),@boot,DATEADD(second,60,GETUTCDATE()),10);
  THROW 51003,'Concurrent reservation accepted',1;
 END TRY
 BEGIN CATCH
  IF ERROR_NUMBER() NOT IN (2601,2627) THROW;
 END CATCH;
 PRINT 'PASS: shared group, boot reuse, active attempt uniqueness';
 ROLLBACK;
 PRINT 'PASS: cross-tenant printer assignment denied. Test rolled back.';
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
