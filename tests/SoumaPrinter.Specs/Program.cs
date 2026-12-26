using System.Security.Cryptography;
using SoumaPrinter;
int passed=0;
void Check(bool ok,string name){
 if(!ok) throw new Exception(name);
 Console.WriteLine("PASS "+name);passed++;
}
void Denied(Action operation,string name){
 try{operation();}catch(InvalidOperationException){Check(true,name);return;}
 throw new Exception(name);
}
var tenant=Guid.NewGuid();
var actor=Guid.NewGuid();
var now=new DateTime(2026,3,21,0,0,0,DateTimeKind.Utc);
var client = PrinterClient.Create(
    tenant,
    "TEST-PC-01",
    "SOUMA-TEST-SERVICE-01");

client.Approve(actor); 
var printer=new Printer(client,"A","A","virtual");
var state=new PrinterStatus(printer);
var model = new CardModel(tenant, " 000Classic ", " کارت کلاسیک ");
Check(model.Code == "000Classic" && model.Title == "کارت کلاسیک" && model.Active &&
      model.PreviewMode == CardPreviewMode.Disabled, "card model defaults and code");
var modelId = model.Id;
model.Rename("کلاسیک");
Check(model.Id == modelId && model.Title == "کلاسیک" && model.Code == "000Classic", "model rename preserves key");
Denied(() => new CardModel(tenant, " ", "name"), "missing model code");
Denied(() => new CardModel(tenant, new string('a',51), "name"), "model code length");
Denied(() => model.Rename(" "), "missing model title");
Denied(() => model.Rename(new string('ب',151)), "model title length");
Denied(() => model.SetPreviewMode((CardPreviewMode)255), "unknown preview mode");
Check(model.PreviewMode == CardPreviewMode.Disabled && model.Title == "کلاسیک", "failed changes preserve model");
var key = RandomNumberGenerator.GetBytes(32);
byte[] content = "synthetic job fixture"u8.ToArray();
EzCadJob Draft(string name, CardSide side = CardSide.Front) =>
    EzCadJob.Create(model, " Classic ", " قالب ", side, name, content, actor, "test-key", key, "2");
void CorruptDenied(Action action, string test)
{
    try { action(); } catch (CryptographicException) { Check(true, test); return; }
    throw new Exception(test);
}
Denied(() => Draft("a.pdf"), "invalid job extension");
Denied(() => Draft("../fake.ezd"), "job path rejected");
Denied(() => Draft(@"C:\fake.ezd"), "absolute job path rejected");
Denied(() => Draft(".ezd"), "missing file stem");
Denied(() => Draft("front.ezd", (CardSide)9), "invalid job side");
Denied(() => EzCadJob.Create(model,"A","B",CardSide.Front,"a.ezd",[],actor,"ref",key), "empty job rejected");
Denied(() => EzCadJob.Create(model,"A","B",CardSide.Front,"a.ezd",content,actor,"ref",new byte[16]), "wrong key length");
var front=Draft("A.ezd");
Check(front.JobCode=="Classic" && front.Side=="F" && !front.Active && !front.IsDefault && front.VersionNo==1,"job draft");
Check(front.FileHash.SequenceEqual(SHA256.HashData(content)), "plaintext digest");
Check(!front.Ciphertext.SequenceEqual(Draft("A.ezd").Ciphertext), "fresh encrypted envelopes");
front.FileHash[0]^=1;
front.Ciphertext[0]^=1;
Check(front.FileHash.SequenceEqual(SHA256.HashData(content)) && front.Ciphertext[0]==1,"defensive job copies");
Denied(front.Activate,"unapproved activation");
Denied(() => front.SetDefault(),"inactive default");
Denied(() => front.Approve(Guid.Empty,key),"empty job approver");
CorruptDenied(() => front.Approve(actor,RandomNumberGenerator.GetBytes(32)), "incorrect job key");
Check(front.ApprovedBy==null,"failure leaves job unapproved");
front.Approve(actor,key);
Denied(()=>front.Approve(actor,key),"repeat approval denied");
front.Activate();
front.SetDefault();
front.Rename("روی کارت");
var revision=front.NextVersion("new.ezd",content,actor,"test-key",key);
Check(revision.Id!=front.Id && revision.VersionNo==2 && !revision.Active && revision.ApprovedBy==null &&
      !revision.IsDefault && revision.JobCode==front.JobCode && revision.Side==front.Side,"independent job revision");
revision.Approve(actor,key);
revision.Activate();
var form = FormVersion.Create(model, "{}", actor);
Check(form.TenantId == tenant && form.ModelId == model.Id && form.VersionNo == 1 &&
      !form.Published && form.CreatedBy == actor, "form draft identity");
Denied(() => FormVersion.Create(model, "{}", Guid.Empty), "missing form creator");
Denied(() => form.CreateRevision(actor), "cannot fork draft");
foreach (var invalid in new[] { " ", "{", "null", "[]", "{\"x\":1,\"x\":2}" })
    Denied(() => form.ChangeLayout(invalid), "reject invalid layout " + invalid);
Check(form.LayoutJson == "{}", "failed edit preserves layout");
const string layout = "{\"rows\":[{\"label\":\"نام\"}]}";
form.ChangeLayout(layout);
form.Publish();
Denied(() => form.ChangeLayout("{}"), "published layout immutable");
Denied(() => form.Publish(), "cannot publish twice");
Denied(() => form.CreateRevision(Guid.Empty), "missing revision creator");
var editor = Guid.NewGuid();
var nextForm = form.CreateRevision(editor);
Check(nextForm.Id != form.Id && nextForm.ModelId == model.Id && nextForm.TenantId == tenant &&
      nextForm.CreatedBy == editor && nextForm.VersionNo == 2 && !nextForm.Published &&
      nextForm.LayoutJson == layout, "new draft inherits layout and ownership");
nextForm.ChangeLayout("{}");
Check(form.Published && form.LayoutJson == layout && form.VersionNo == 1, "original form unchanged");
var foreignForm = FormVersion.Create(new CardModel(Guid.NewGuid(), "OTHER", "Other"), "{}", actor);
foreignForm.Publish();
var plan = model.CreatePlan(form, front);
var back = Draft("back.EZD",CardSide.Back);
back.Approve(actor,key);
back.Activate();
back.SetDefault();
Denied(()=>revision.SetDefault(back),"cross side default rejected");
Check(front.IsDefault && back.IsDefault,"separate front and back defaults");
var duplex = model.CreatePlan(form,front,back);
Check(plan.Back == null && duplex.Back == back, "one and two sided plans");
Denied(() => model.CreatePlan(form,back,front), "reversed job sides");
Denied(() => model.CreatePlan(nextForm,front), "unpublished form");
Denied(() => model.CreatePlan(foreignForm,front), "foreign form");
Denied(() => new CardModel(tenant,"OTHER","مدل دوم").CreatePlan(form,front), "mismatched model");
back.Deactivate();
Check(!back.IsDefault,"deactivation clears default");
Denied(() => model.CreatePlan(form,front,back), "inactive back job");
back.Activate();
var contract=new ApiContract(tenant){SourceId=Guid.NewGuid()};
var region = new Region(tenant, " 01 ", " منطقه اول ");
var branch = region.AddBranch(" 0007 ", " شعبه مرکزی ");
Check(region.Code == "01" && branch.Code == "0007" && branch.Title == "شعبه مرکزی", "branch codes preserve leading zeros");
Check(branch.TenantId == tenant && branch.RegionId == region.Id, "branch inherits tenant and region");
Denied(() => new Region(tenant, " ", "name"), "missing region code");
Denied(() => region.AddBranch("1", ""), "missing branch title");
Denied(() => region.AddBranch(new string('1',41), "name"), "branch code length");
Denied(() => region.Rename(new string('a',121)), "region title length");
Denied(() => branch.Rename("one\ntwo"), "control characters");
Check(branch.Title == "شعبه مرکزی" && region.Title == "منطقه اول", "failed changes leave data intact");
var foreign = new Region(Guid.NewGuid(), "01", "other");
Denied(() => branch.MoveTo(foreign), "cross tenant branch move");
Check(branch.RegionId == region.Id, "rejected move preserves region");
var other = new Region(tenant, "02", "منطقه دوم");
branch.MoveTo(other);
branch.Rename("شعبه ۷");
Check(branch.RegionId == other.Id && branch.Title == "شعبه ۷" && branch.Code == "0007", "same tenant move and rename");
var bankCard = new CardType(tenant, " 001b ", " کارت بانکی ");
var gift = new CardType(tenant, "GIFT", "کارت هدیه");
var custom = new CardType(tenant, "MEMBER-01", "کارت عضویت");
Check(bankCard.Code == "001b" && bankCard.Title == "کارت بانکی", "card type preserves API code");
Check(custom.TenantId == tenant && custom.Id != gift.Id, "custom card category");
var originalId = gift.Id;
gift.Rename(" هدیه سازمانی ");
Check(gift.Id == originalId && gift.Code == "GIFT" && gift.Title == "هدیه سازمانی", "rename preserves identity");
Denied(() => new CardType(tenant, " ", "name"), "missing card code");
Denied(() => new CardType(tenant, "X", " "), "missing card title");
Denied(() => new CardType(tenant, new string('a', 51), "name"), "card code length");
Denied(() => gift.Rename(new string('a', 101)), "card title length");
Denied(() => gift.Rename("one\ntwo"), "invalid card title");
Check(gift.Title == "هدیه سازمانی", "rejected rename preserves card title");
var limit = new CardType(tenant, new string('a', 50), new string('ب', 100));
Check(limit.Code.Length == 50 && limit.Title.Length == 100, "card type length boundaries");
var initial = new RequestType(tenant, " 001a ", " ایجادی ");
var replacementType = new RequestType(tenant, "REPLACE", "المثنی");
var renewal = new RequestType(tenant, "RENEW", "تمدید");
var exchange = new RequestType(tenant, "REISSUE", "تعویض");
var normal = new Priority(tenant, " 000n ", " عادی ", 0);
var urgent = new Priority(tenant, "URGENT", "فوری", 100);
var source = new OrderSource(branch, contract, bankCard, initial, normal);
Check(normal.Code == "000n" && normal.Title == "عادی", "priority code preserves case and zeros");
Denied(() => new Priority(tenant, " ", "name", 1), "missing priority code");
Denied(() => new Priority(tenant, "X", " ", 1), "missing priority title");
Denied(() => new Priority(tenant, new string('a', 41), "name", 1), "priority code length");
Denied(() => normal.Rename(new string('a', 101)), "priority title length");
Denied(() => normal.Rename("one\ntwo"), "priority title control character");
Check(normal.Title == "عادی", "failed priority rename leaves title intact");
var maximum = new Priority(tenant, new string('x', 40), new string('ب', 100), int.MaxValue);
Check(maximum.Code.Length == 40 && maximum.Title.Length == 100, "priority length boundaries");
var foreignPriority = new Priority(foreign.TenantId!.Value, normal.Code, normal.Title, 0);
Denied(() => PrintOrder.Create("foreign", "priority", source with { Priority = foreignPriority }, plan),
    "cross tenant priority denied");
var urgentSource = source with { Priority = urgent };
var earlier = PrintOrder.Create("priority", "1", urgentSource, plan);
var standard = PrintOrder.Create("priority", "2", source, plan);
urgent.Rename("خیلی فوری");
urgent.ChangeWeight(200);
var later = PrintOrder.Create("priority", "3", urgentSource, plan);
Check(earlier.Weight == 100 && later.Weight == 200 && earlier.PriorityId == later.PriorityId &&
      urgent.Code == "URGENT" && urgent.Title == "خیلی فوری", "priority snapshot across catalog changes");
var candidates = new[] { standard, earlier, later }.AsQueryable();
Check(candidates.ByPrintPriority(tenant).SequenceEqual(new[] { later, earlier, standard }),
    "higher snapshot weights first");
Check(!candidates.ByPrintPriority(foreign.TenantId.Value).Any(), "queue tenant isolation");
var sameRank = PrintOrder.Create("priority", "4", source, plan);
var tied = new[] { sameRank, standard }.AsQueryable().ByPrintPriority(tenant).ToArray();
Check(tied[0].CreatedUtc < tied[1].CreatedUtc ||
      (tied[0].CreatedUtc == tied[1].CreatedUtc && tied[0].Id.CompareTo(tied[1].Id) < 0),
    "equal weights use creation time then ID");
Check(initial.Code == "001a" && initial.Title == "ایجادی", "request code preserves case and zeros");
Denied(() => new RequestType(tenant, " ", "name"), "missing request code");
Denied(() => new RequestType(tenant, "X", " "), "missing request title");
Denied(() => new RequestType(tenant, new string('1', 51), "name"), "request code length");
Denied(() => new RequestType(tenant, "A\nB", "name"), "request code control character");
Denied(() => renewal.Rename(new string('a', 101)), "request title length");
Check(renewal.Title == "تمدید", "failed request rename preserves title");
var customRequest = new RequestType(tenant, new string('X', 50), new string('ب', 100));
Check(customRequest.Code.Length == 50 && customRequest.Title.Length == 100, "custom request at length boundaries");
var foreignRequest = new RequestType(foreign.TenantId!.Value, initial.Code, initial.Title);
Denied(() => PrintOrder.Create("foreign", "1", source with { Request = foreignRequest }, plan),
    "same request code in another tenant");
var renewalOrder = PrintOrder.Create("renew", "1", source with { Request = renewal }, plan);
var exchangeOrder = PrintOrder.Create("exchange", "1", source with { Request = exchange }, plan);
renewal.Rename(" تمدید اعتبار ");
Check(renewalOrder.RequestTypeId == renewal.Id && renewal.Title == "تمدید اعتبار" && renewal.Code == "RENEW",
    "rename preserves request identity on existing orders");
Check(exchangeOrder.RequestTypeId == exchange.Id && exchangeOrder.CardTypeId == renewalOrder.CardTypeId &&
      exchangeOrder.RequestTypeId != renewalOrder.RequestTypeId, "exchange and renewal are independent requests");
var giftSource = source with { Card = gift };
var giftOrder = PrintOrder.Create("gift", "1", giftSource, plan);
var giftReplacement = PrintOrder.Create("gift", "2", giftSource with { Request = replacementType }, plan);
Check(giftOrder.CardTypeId == gift.Id && giftReplacement.CardTypeId == gift.Id &&
      giftReplacement.RequestTypeId == replacementType.Id && giftOrder.RequestTypeId != giftReplacement.RequestTypeId,
      "gift and replacement gift share a card category");
PrintOrder Next()=>PrintOrder.Create("fixture",Guid.NewGuid().ToString(),source,plan);
model.SetPreviewMode(CardPreviewMode.PreviewOnly);
var previous = Next();
Check(previous.Status == PrintState.Queued, "preview only does not block queue");
model.SetPreviewMode(CardPreviewMode.ApprovalRequired);
previous.RequirePreviewIfNeeded(model);
Check(previous.Status == PrintState.Ready, "stricter policy moves pending card to review");
var pending = Next();
Check(pending.Status == PrintState.Ready && !new[]{pending}.AsQueryable().ByPrintPriority(tenant).Any(),
      "preview pending outside print queue");
Denied(() => pending.ConfirmPreview(Guid.Empty), "missing preview approver");
pending.ConfirmPreview(actor);
Check(pending.Status == PrintState.Queued && pending.PreviewApprovedBy == actor, "confirmed preview enters queue");
Denied(() => pending.ConfirmPreview(Guid.NewGuid()), "preview approver cannot be overwritten");
model.SetPreviewMode(CardPreviewMode.Disabled);
void Send(Control cmd)=>new PrinterCommand(state,cmd,Guid.NewGuid(),actor,now).Execute(printer,state,now);
state.Heartbeat(state.BootId,now,true,true);
Denied(()=>Send(Control.Start),"locked device");
Send(Control.Unlock);
printer.AssignBranch(branch);
printer.AssignModel(model);
Denied(()=>Next().Begin(printer,state,plan,now),"explicit start");
Send(Control.Start);
model.Deactivate();
Denied(()=>Next(),"inactive model blocks creation");
Denied(()=>pending.Begin(printer,state,plan,now),"inactive model blocks queued job");
model.Activate();
Denied(()=>pending.Begin(printer,state,duplex,now),"cannot replace saved job plan");
Check(pending.Status==PrintState.Queued && state.Mode==QueueMode.Waiting,"invalid model leaves device idle");
var foreignCard = new CardType(foreign.TenantId!.Value, bankCard.Code, bankCard.Title);
Denied(() => PrintOrder.Create("ref", "item", source with { Card = foreignCard }, plan), "same card code in another tenant");
// Step 11: the ready printer must still be assigned to the order branch.
{
    var sample = Next();
    var link = printer.RemoveBranch(branch);
    Check(link.Matches(printer, branch) && link.MatchesOrder(sample), "branch link matches order");
    Denied(() => sample.Begin(printer, state, plan, now), "missing branch blocks printing");
    var elsewhere = region.AddBranch("1111", "Other branch");
    printer.AssignBranch(elsewhere);
    Denied(() => sample.Begin(printer, state, plan, now), "wrong branch blocks printing");
    Check(state.Running && state.Mode == QueueMode.Waiting && sample.PrinterId == null &&
          sample.Status == PrintState.Queued, "branch rejection preserves queue and order");
    var restored = printer.AssignBranch(branch);
    Check(restored.Id != link.Id && printer.SupportsOrderBranch(sample), "reassigned branch allowed");
    printer.RemoveBranch(elsewhere);
}

// Step 12: exercise the model restriction while the queue is ready.
{
    var candidate = Next();
    var otherModel = new CardModel(tenant, "OTHER-12", "Other");
    var extra = new CardModel(tenant, "EXTRA-12", "Extra");
    var external = new CardModel(Guid.NewGuid(), model.Code, model.Title);
    var removed = printer.RemoveModel(model);
    Check(removed.PrinterId == printer.Id && removed.ModelId == model.Id &&
          removed.TenantId == tenant && removed.Id != Guid.Empty, "model link identity");
    Denied(() => candidate.Begin(printer, state, plan, now), "no assigned model blocks printing");
    Denied(() => printer.RemoveModel(model), "absent assignment");
    Denied(() => printer.AssignModels([]), "empty assignment batch");
    Denied(() => printer.AssignModels([extra, external]), "foreign card model");
    Denied(() => printer.AssignModels([extra, extra]), "duplicate in model batch");
    extra.Deactivate();
    Denied(() => printer.AssignModels([otherModel, extra]), "inactive model in batch");
    Check(printer.Models.Count == 0, "failed model batches are atomic");
    extra.Activate();
    printer.AssignModel(otherModel);
    Denied(() => candidate.Begin(printer, state, plan, now), "different assigned model blocks printing");
    Check(candidate.Status == PrintState.Queued && candidate.PrinterId == null &&
          state.Mode == QueueMode.Waiting && state.Running, "model rejection leaves queue unchanged");
    Denied(() => printer.AssignModels([extra, otherModel]), "existing assignment in batch");
    Check(!printer.HasModel(extra.Id), "no partial additions");
    var links = printer.AssignModels([model, extra]);
    Check(links.Count == 2 && printer.Models.Count == 3 && links[0].Id != removed.Id,
        "batch reassigns with fresh identity");
    Denied(() => printer.AssignModel(model), "duplicate model assignment");
    Denied(() => printer.RemoveModel(external), "foreign removal rejected");
    Check(!printer.SupportsOrderModel(candidate, otherModel), "wrong model for order");
    Check(!printer.SupportsOrderModel(candidate, external), "same code in another tenant rejected");
    model.Deactivate();
    Check(printer.HasModel(model.Id) && !printer.SupportsOrderModel(candidate, model),
        "disabled model retains assignment but cannot print");
    model.Activate();
    Check(printer.SupportsOrderModel(candidate, model), "reactivated model allowed");
    var secondClient = PrinterClient.Create(tenant, "MODEL-PC", "MODEL-SERVICE");
    secondClient.Approve(actor);
    var anotherPrinter = new Printer(secondClient, "P12", "Second", "Virtual");
    anotherPrinter.AssignModel(model);
    printer.RemoveModel(model);
    Check(anotherPrinter.SupportsOrderModel(candidate, model) && !printer.HasModel(model.Id),
        "printers have independent assignments");
    printer.AssignModel(model);
}
// Step 13 - telemetry and recovery
{
    var status13 = new PrinterStatus(printer);
    var clock13 = now;
    void Beat13() => status13.Heartbeat(status13.BootId, clock13, true, true);
    void Cmd13(Control cmd) => new PrinterCommand(status13, cmd, Guid.NewGuid(), actor, clock13)
        .Execute(printer, status13, clock13);
    var boot13 = status13.BootId;
    var sensors13 = new PrinterSensors(true, false, null, false, true);
    Check(!status13.IsOnline(now), "new device offline");
    status13.Heartbeat(boot13, now, true, true, "1.2.3", sensors13);
    Check(status13.ReadSensors() == sensors13 && status13.ServiceVersion == "1.2.3", "sensor roundtrip including unknown");
    Denied(() => status13.Heartbeat(boot13, now.AddTicks(-1), false, false), "old heartbeat");
    Denied(() => status13.Heartbeat(boot13, now, false, false, new string('A',51)), "invalid version");
    Denied(() => status13.Heartbeat(boot13, now, false, false, errorCode:"free text"), "error code only");
    Check(status13.ReadSensors() == sensors13 && status13.DeviceReady, "invalid telemetry atomic");
    Cmd13(Control.Start);
    Check(status13.CanAcceptOrder(now) && !status13.CanAcceptOrder(now.AddSeconds(30)), "heartbeat boundary");
    Check(!status13.ExpireHeartbeat(now.AddSeconds(29)), "early poll ignored");
    clock13 = now.AddSeconds(30);
    Check(status13.ExpireHeartbeat(clock13) && !status13.ExpireHeartbeat(clock13), "expire once");
    Check(status13.Mode == QueueMode.Disconnected && !status13.Running && !status13.LicenseValid &&
        !status13.DeviceReady && status13.SensorsJson == null, "disconnect clears readiness");
    Denied(() => status13.Heartbeat(boot13, clock13, true, true), "old boot rejected");
    Beat13();
    Check(status13.Mode == QueueMode.Stopped && !status13.Running, "reconnected needs start");
    Cmd13(Control.Start);
    clock13 = clock13.AddSeconds(31);
    Beat13();
    Check(!status13.Running, "missed poll cannot resume");
    Cmd13(Control.Start);
    status13.Heartbeat(status13.BootId, clock13, true, false);
    Check(!status13.Running, "license loss stops waiting queue");
    Beat13();
    Cmd13(Control.Start);
    status13.Heartbeat(status13.BootId, clock13, true, true, errorCode:"E_FEEDER");
    Check(!status13.DeviceReady && !status13.Running && status13.Mode == QueueMode.Error, "idle fault latched");
    Denied(() => status13.AcknowledgeError(status13.BootId, actor, clock13), "unresolved fault");
    Cmd13(Control.Stop);
    status13.Restart();
    Beat13();
    Check(status13.Mode == QueueMode.Error && status13.LastError == "E_FEEDER", "restart retains error");
    Denied(() => Cmd13(Control.Start), "unacknowledged error blocks start");
    Denied(() => status13.AcknowledgeError(status13.BootId, Guid.Empty, clock13), "operator required");
    status13.AcknowledgeError(status13.BootId, actor, clock13);
    Check(status13.Mode == QueueMode.Stopped && !status13.Running && status13.LastError == null, "ack never starts");
    foreach (var scenario13 in new[] { "fault", "disconnect", "late" })
    {
        status13 = new PrinterStatus(printer);
        Beat13();
        Cmd13(Control.Start);
        var card13 = Next();
        var attempt13 = card13.Begin(printer, status13, plan, clock13);
        card13.Record(attempt13, status13, contract, clock13.AddSeconds(1), 30);
        Cmd13(Control.Stop);
        clock13 = clock13.AddSeconds(30);
        if (scenario13 == "fault")
            status13.Heartbeat(status13.BootId, clock13.AddSeconds(-1), false, true, errorCode:"JAM");
        else if (scenario13 == "disconnect")
            status13.ExpireHeartbeat(clock13);
        Beat13();
        Check(status13.Mode == QueueMode.Review && status13.CurrentStep == 30, "retain card step " + scenario13);
        Denied(() => status13.AcknowledgeError(status13.BootId, actor, clock13), "review cannot be dismissed");
        Denied(() => Cmd13(Control.Start), "review blocks start");
        var sent13 = card13.Record(attempt13, status13, contract, clock13, 100, new DeviceResult(true,true,true,true));
        Check(sent13 == null && card13.Status == PrintState.NeedsReview && status13.Mode == QueueMode.Review,
            "late success cannot complete interrupted order " + scenario13);
    }
}
// Step 14 - independent commands for the selected devices
{
    var a14 = new PrinterStatus(printer);
    var client14 = PrinterClient.Create(tenant, "PC14", "SERVICE14");
    client14.Approve(actor);
    var p14 = new Printer(client14, "P14", "Second", "Virtual");
    var b14 = new PrinterStatus(p14);
    a14.Heartbeat(a14.BootId, now, true, true);
    b14.Heartbeat(b14.BootId, now, true, true);
    PrinterCommand Issue14(Control kind) => new(a14, kind, Guid.NewGuid(), actor, now);
    void Send14(Control kind) => Issue14(kind).Execute(printer, a14, now);
    Denied(() => PrinterCommand.CreateGroup(tenant, [], Control.Start, actor, now), "empty command group");
    Denied(() => PrinterCommand.CreateGroup(tenant, [a14,a14], Control.Start, actor, now), "duplicate target");
    Denied(() => PrinterCommand.CreateGroup(Guid.NewGuid(), [a14], Control.Stop, actor, now), "foreign tenant group");
    Denied(() => Issue14((Control)88), "unknown command");
    Denied(() => new PrinterCommand(a14,Control.Start,Guid.Empty,actor,now), "empty group id");
    Denied(() => new PrinterCommand(a14,Control.Start,Guid.NewGuid(),Guid.Empty,now), "missing actor");
    var group14 = PrinterCommand.CreateGroup(tenant, [a14,b14], Control.Start, actor, now);
    Check(group14.Count == 2 && group14[0].GroupKey == group14[1].GroupKey &&
        group14[0].CommandKey != group14[1].CommandKey, "group correlation and distinct keys");
    Denied(() => group14[0].Execute(p14,b14,now), "wrong command destination");
    Check(group14[0].ReceivedUtc == null, "wrong target cannot consume command");
    Check(group14[1].ApplyTo(p14,b14,now) == CommandOutcome.Rejected &&
        group14[1].ExecutedUtc == null && group14[1].ReceivedUtc == now, "locked member rejected");
    Check(group14[0].ApplyTo(printer,a14,now) == CommandOutcome.Applied &&
        a14.Running && group14[0].ExecutedUtc == now, "other group member applied");
    Send14(Control.Pause);
    Check(a14.Mode == QueueMode.Paused && !a14.Running, "pause waiting");
    Denied(() => Send14(Control.Start), "paused queue requires resume");
    Send14(Control.Resume);
    Send14(Control.Stop);
    group14[0].Execute(printer,a14,now.AddSeconds(1));
    Check(!a14.Running && group14[0].ExecutedUtc == now, "applied command replay ignored");
    Denied(() => Send14(Control.Resume), "resume cannot start stopped queue");
    Denied(() => Send14(Control.Pause), "idle pause rejected");
    var old14 = Issue14(Control.Start);
    Check(old14.SupersedeBy(Issue14(Control.Stop)) && !old14.SupersedeBy(Issue14(Control.Stop)), "stop replaces pending start once");
    Check(old14.ApplyTo(printer,a14,now) == CommandOutcome.Superseded && !a14.Running, "cancelled start ignored");
    Check(Issue14(Control.Unlock).SupersedeBy(Issue14(Control.Lock)), "lock replaces pending unlock");
    Check(!Issue14(Control.Stop).SupersedeBy(Issue14(Control.Start)), "start cannot cancel stop");
    var late14 = Issue14(Control.Start);
    Check(!late14.Expire(now.AddSeconds(29)) && late14.Expire(now.AddSeconds(30)), "command lifetime boundary");
    Check(late14.ResultCode == "EXPIRED" && late14.ExecutedUtc == null, "expired result");
    var stale14 = Issue14(Control.Start);
    a14.Restart();
    stale14.Execute(printer,a14,now);
    Check(stale14.ResultCode == "STALE_SESSION", "old boot result");
    a14.Heartbeat(a14.BootId, now, true, true);
    Send14(Control.Start);
    var card14 = Next();
    var attempt14 = card14.Begin(printer,a14,plan,now);
    Send14(Control.Pause);
    Check(!a14.Running && a14.Mode == QueueMode.Printing, "pause drains current card");
    Denied(() => Send14(Control.Resume), "no resume before card exits");
    card14.Record(attempt14,a14,contract,now.AddSeconds(1),100,new DeviceResult(true,false,true,true));
    Check(card14.Status == PrintState.Completed && a14.Mode == QueueMode.Paused, "pause after completed card");
    Send14(Control.Resume);
    Check(a14.Mode == QueueMode.Waiting, "resume waits for new work");
    Send14(Control.Stop);
}
var order=Next();
revision.SetDefault(front);
Check(revision.IsDefault && !front.IsDefault && order.FrontJobId==front.Id,"default change preserves order");
Denied(()=>order.Begin(printer,state,model.CreatePlan(form,revision),now),"revision substitution rejected");
var attempt=order.Begin(printer,state,plan,now);
bool received=false;
void ReadJob(EzCadJob job,string sdk,DateTime at) =>
    job.UseForOrder(order,attempt,state,model,sdk,at,key,(bytes,id)=>received=id==front.Id && bytes.SequenceEqual(content));
Denied(()=>ReadJob(revision,"2",now),"wrong revision cannot be read");
Denied(()=>ReadJob(front,"3",now),"incompatible SDK rejected");
Denied(()=>ReadJob(front,"2",attempt.DeadlineUtc),"expired job read rejected");
Check(!received,"invalid reads never expose job");
ReadJob(front,"2",now);
Check(received,"verified job bytes for active attempt");
// Simulate damaged storage without granting write access in the domain API.
var field=typeof(EzCadJob).GetField("_ciphertext",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
var damaged=(byte[])field.GetValue(front)!;
damaged[^1]^=1;
received=false;
CorruptDenied(()=>ReadJob(front,"2",now),"tampered ciphertext rejected");
Check(!received,"tampered job never reaches callback");
damaged[^1]^=1;
Denied(()=>Next().Begin(printer,state,plan,now),"exclusive reservation");
Send(Control.Stop);
Check(state.Mode==QueueMode.Stopping,"stop waits");
var result=new DeviceResult(true,false,true,true);
var delivery=order.Record(attempt,state,contract,now.AddSeconds(20),100,result)!;
Denied(()=>ReadJob(front,"2",now),"completed order cannot reopen job");
Check(state.Mode==QueueMode.Stopped && order.Status==PrintState.Completed,"finish current card");
Check(order.StartDate=="14050101" && order.StartTime=="033000" && order.DurationMs==20000,"Persian clock");
order.RegisterBankResult(delivery,BankState.ConnectionFailed);
Check(order.Status==PrintState.Completed && order.BankStatus==BankState.ConnectionFailed,"bank independence");
var request=new ReprintRequest(order,actor,"damaged");
Denied(()=>request.Redeem(order,plan),"approval required");
request.Decide(Guid.NewGuid(),true,now);
model.SetPreviewMode(CardPreviewMode.ApprovalRequired);
var replacement=request.Redeem(order,plan);
Check(replacement.Status==PrintState.Ready && replacement.PreviewApprovedBy==null,"reprint needs fresh preview");
replacement.ConfirmPreview(actor);
model.SetPreviewMode(CardPreviewMode.Disabled);
Check(replacement.OriginalOrderId==order.Id && replacement.IssueNo==1,"reprint lineage");
Check(replacement.Weight == order.Weight && replacement.PriorityId == order.PriorityId, "reprint keeps priority");
Check(new[] { order, replacement }.AsQueryable().ByPrintPriority(tenant).Single() == replacement,
    "completed order excluded from queue");
Denied(()=>request.Redeem(order,plan),"single use approval");
Send(Control.Start);
var second=Next();
attempt=second.Begin(printer,state,plan,now);
second.Record(attempt,state,contract,now.AddSeconds(60),50);
Check(second.Status==PrintState.Timeout && !state.Running,"timeout");
Denied(()=>Send(Control.Start),"unresolved physical state");
state=new PrinterStatus(printer);
var stale=new PrinterCommand(state,Control.Start,Guid.NewGuid(),actor,now);
state.Restart();
state.Heartbeat(state.BootId,now,true,true);
stale.Execute(printer,state,now);
Check(!state.Running && stale.CommandStatus==5,"stale Start");
Send(Control.Start);
var third=Next();
attempt=third.Begin(printer,state,plan,now);
state.Restart();
third.Record(attempt,state,contract,now.AddSeconds(2),20);
Check(third.Status==PrintState.NeedsReview && state.Mode==QueueMode.Review,"interrupted card");
// ======================================================
// STEP 08 - FORM FIELD DOMAIN TESTS
// ======================================================

{
    var fieldTenant = Guid.NewGuid();

    var fieldCreator = Guid.NewGuid();

    var fieldEditor = Guid.NewGuid();

    var fieldModel = new CardModel(
        fieldTenant,
        "FIELD_TEST",
        "مدل آزمایشی فرم");

    var fieldForm = FormVersion.Create(
        fieldModel,
        "{}",
        fieldCreator);

    // --------------------------------------------------
    // 01 - Create empty form
    // --------------------------------------------------

    Check(
        fieldForm.Fields.Count == 0,
        "Form starts without fields");

    // --------------------------------------------------
    // 02 - Create first field
    // --------------------------------------------------

    var firstNameField = fieldForm.AddField(
        "FirstName",
        "نام",
        "Text",
        1,
        required: true,
        sensitive: true,
        rulesJson: "{\"maxLength\":50}",
        frontVariable: "FirstName");

    Check(
        firstNameField.Id != Guid.Empty,
        "Field identity generated");

    Check(
        firstNameField.TenantId == fieldTenant,
        "Field inherits tenant");

    Check(
        firstNameField.FormId == fieldForm.Id,
        "Field belongs to form");

    Check(
        firstNameField.FieldKey == "FirstName",
        "Field key saved");

    Check(
        firstNameField.Label == "نام",
        "Persian field label saved");

    Check(
        firstNameField.DataKind == "Text",
        "Field data kind saved");

    Check(
        firstNameField.Required,
        "Required field enabled");

    Check(
        firstNameField.Sensitive,
        "Sensitive field enabled");

    Check(
        fieldForm.Fields.Count == 1,
        "Field added to collection");

    // --------------------------------------------------
    // 03 - Search
    // --------------------------------------------------

    Check(
        fieldForm.HasField("FirstName"),
        "Find field by key");

    Check(
        fieldForm.HasField("firstname"),
        "Case insensitive field search");

    Check(
        fieldForm.HasField(" FirstName "),
        "Trimmed field search");

    Check(
        fieldForm.GetField(firstNameField.Id)
            == firstNameField,
        "Get field by identifier");

    Check(
        fieldForm.GetField("FIRSTNAME")
            == firstNameField,
        "Get field by normalized key");

    Check(
        !fieldForm.HasField("Unknown"),
        "Unknown field does not exist");

    Denied(
        () => fieldForm.GetField("Unknown"),
        "Unknown field rejected");

    Denied(
        () => fieldForm.GetField(Guid.Empty),
        "Empty field identifier rejected");

    // --------------------------------------------------
    // 04 - Duplicate fields
    // --------------------------------------------------

    Denied(
        () => fieldForm.AddField(
            "FirstName",
            "نام تکراری",
            "Text",
            2),
        "Duplicate field rejected");

    Denied(
        () => fieldForm.AddField(
            "firstname",
            "نام تکراری",
            "Text",
            2),
        "Duplicate field ignoring case rejected");

    Denied(
        () => fieldForm.AddField(
            " FirstName ",
            "نام تکراری",
            "Text",
            2),
        "Duplicate trimmed key rejected");

    Check(
        fieldForm.Fields.Count == 1,
        "Rejected duplicates preserve collection");

    // --------------------------------------------------
    // 05 - Field key validation
    // --------------------------------------------------

    Denied(
        () => fieldForm.AddField(
            "",
            "آزمایش",
            "Text",
            2),
        "Empty field key rejected");

    Denied(
        () => fieldForm.AddField(
            "123Name",
            "آزمایش",
            "Text",
            2),
        "Numeric first character rejected");

    Denied(
        () => fieldForm.AddField(
            "First Name",
            "آزمایش",
            "Text",
            2),
        "Spaces in field key rejected");

    Denied(
        () => fieldForm.AddField(
            "Name@",
            "آزمایش",
            "Text",
            2),
        "Invalid field key character rejected");

    Denied(
        () => fieldForm.AddField(
            new string('A', 81),
            "آزمایش",
            "Text",
            2),
        "Field key length enforced");

    // --------------------------------------------------
    // 06 - Label and data kind validation
    // --------------------------------------------------

    Denied(
        () => fieldForm.AddField(
            "TestLabel",
            " ",
            "Text",
            2),
        "Empty label rejected");

    Denied(
        () => fieldForm.AddField(
            "TestLabel",
            new string('ب', 151),
            "Text",
            2),
        "Label length enforced");

    Denied(
        () => fieldForm.AddField(
            "TestKind",
            "نوع",
            "",
            2),
        "Empty data kind rejected");

    Denied(
        () => fieldForm.AddField(
            "TestKind",
            "نوع",
            new string('A', 41),
            2),
        "Data kind length enforced");

    Denied(
        () => fieldForm.AddField(
            "TestPosition",
            "موقعیت",
            "Text",
            -1),
        "Negative position rejected");

    // --------------------------------------------------
    // 07 - JSON validation
    // --------------------------------------------------

    Denied(
        () => fieldForm.AddField(
            "BadRules",
            "قواعد",
            "Text",
            2,
            rulesJson: "{"),
        "Malformed rules rejected");

    Denied(
        () => fieldForm.AddField(
            "BadRules",
            "قواعد",
            "Text",
            2,
            rulesJson: "[]"),
        "Array rules rejected");

    Denied(
        () => fieldForm.AddField(
            "BadRules",
            "قواعد",
            "Text",
            2,
            rulesJson: "{\"x\":1,\"x\":2}"),
        "Duplicate JSON properties rejected");

    firstNameField.ChangeRules(
        fieldForm,
        "{\"minLength\":1,\"maxLength\":70}");

    Check(
        firstNameField.RulesJson ==
            "{\"minLength\":1,\"maxLength\":70}",
        "Field rules updated");

    var previousRules = firstNameField.RulesJson;

    Denied(
        () => firstNameField.ChangeRules(
            fieldForm,
            "{invalid}"),
        "Invalid rules update rejected");

    Check(
        firstNameField.RulesJson == previousRules,
        "Failed rules update preserves original");

    // --------------------------------------------------
    // 08 - EZCAD variable mapping
    // --------------------------------------------------

    Check(
        firstNameField.HasFrontVariable(),
        "Front variable detected");

    Check(
        !firstNameField.HasBackVariable(),
        "Missing back variable detected");

    Check(
        firstNameField.IsPrintable(),
        "Printable field detected");

    firstNameField.SetPrintVariables(
        fieldForm,
        "FrontName",
        "BackName");

    Check(
        firstNameField.HasFrontVariable() &&
        firstNameField.HasBackVariable(),
        "Double sided variable mapping");

    Denied(
        () => firstNameField.SetPrintVariables(
            fieldForm,
            new string('A', 121),
            null),
        "Front variable length enforced");

    Denied(
        () => firstNameField.SetPrintVariables(
            fieldForm,
            "Valid",
            new string('B', 121)),
        "Back variable length enforced");

    Check(
        firstNameField.FrontVariable == "FrontName" &&
        firstNameField.BackVariable == "BackName",
        "Failed mapping preserves variables");

    firstNameField.ClearPrintVariables(fieldForm);

    Check(
        !firstNameField.IsPrintable(),
        "Print variables cleared");

    firstNameField.SetPrintVariables(
        fieldForm,
        "FirstName",
        null);

    // --------------------------------------------------
    // 09 - Multiple fields and ordering
    // --------------------------------------------------

    var lastNameField = fieldForm.AddField(
        "LastName",
        "نام خانوادگی",
        "Text",
        2,
        required: true,
        sensitive: true,
        frontVariable: "LastName");

    var partAField = fieldForm.AddField(
        "PartA",
        "بخش اول",
        "Text",
        3,
        backVariable: "PartA");

    var extraField = fieldForm.AddField(
        "ExtraText",
        "متن اختیاری",
        "Multiline",
        4);

    Check(
        fieldForm.Fields.Count == 4,
        "Multiple fields added");

    Check(
        fieldForm.GetRequiredFields().Count == 2,
        "Required fields filtered");

    Check(
        fieldForm.GetSensitiveFields().Count == 2,
        "Sensitive fields filtered");

    Check(
        fieldForm.GetPrintableFields().Count == 3,
        "Printable fields filtered");

    Check(
        fieldForm.GetFrontFields().Count == 2,
        "Front fields filtered");

    Check(
        fieldForm.GetBackFields().Count == 1,
        "Back fields filtered");

    Check(
        fieldForm.GetOrderedFields()[0].FieldKey
            == "FirstName",
        "Fields sorted by position");

    extraField.ChangePosition(fieldForm, 0);

    Check(
        fieldForm.GetOrderedFields()[0].FieldKey
            == "ExtraText",
        "Field position updated");

    // --------------------------------------------------
    // 10 - Dynamic settings
    // --------------------------------------------------

    partAField.SetRequired(fieldForm, true);

    Check(
        partAField.Required,
        "Required flag updated");

    partAField.SetSensitive(fieldForm, true);

    Check(
        partAField.Sensitive,
        "Sensitive flag updated");

    partAField.UpdateDefinition(
        fieldForm,
        "بخش اول کارت",
        "Text",
        5,
        true,
        true,
        "{\"maxLength\":30}");

    Check(
        partAField.Label == "بخش اول کارت" &&
        partAField.Position == 5 &&
        partAField.Required &&
        partAField.Sensitive,
        "Field definition updated");

    Denied(
        () => partAField.UpdateDefinition(
            fieldForm,
            "تغییر نامعتبر",
            "Text",
            -1,
            false,
            false),
        "Invalid definition rejected");

    Check(
        partAField.Label == "بخش اول کارت" &&
        partAField.Position == 5 &&
        partAField.Required,
        "Failed definition preserves values");

    // --------------------------------------------------
    // 11 - Tenant and ownership protection
    // --------------------------------------------------

    var anotherFieldForm = FormVersion.Create(
        fieldModel,
        "{}",
        fieldCreator);

    Denied(
        () => firstNameField.ChangePosition(
            anotherFieldForm,
            10),
        "Foreign form modification rejected");

    var foreignFieldModel = new CardModel(
        Guid.NewGuid(),
        "FOREIGN_FIELD_MODEL",
        "مدل سازمان دیگر");

    var foreignFieldForm = FormVersion.Create(
        foreignFieldModel,
        "{}",
        fieldCreator);

    Denied(
        () => firstNameField.SetRequired(
            foreignFieldForm,
            false),
        "Cross tenant modification rejected");

    Denied(
        () => anotherFieldForm.RemoveField(
            firstNameField.Id),
        "Foreign field removal rejected");

    // --------------------------------------------------
    // 12 - Remove draft field
    // --------------------------------------------------

    fieldForm.RemoveField(extraField.Id);

    Check(
        fieldForm.Fields.Count == 3,
        "Draft field removed");

    Check(
        !fieldForm.HasField("ExtraText"),
        "Removed field no longer exists");

    Denied(
        () => fieldForm.RemoveField(extraField.Id),
        "Repeated field removal rejected");

    // --------------------------------------------------
    // 13 - Publish protection
    // --------------------------------------------------

    fieldForm.Publish();

    Check(
        fieldForm.Published,
        "Form with fields published");

    Denied(
        () => fieldForm.AddField(
            "NewField",
            "جدید",
            "Text",
            10),
        "Cannot add field after publication");

    Denied(
        () => fieldForm.RemoveField(
            firstNameField.Id),
        "Cannot remove published field");

    Denied(
        () => firstNameField.ChangePosition(
            fieldForm,
            20),
        "Cannot reorder published field");

    Denied(
        () => firstNameField.SetSensitive(
            fieldForm,
            false),
        "Cannot change published sensitivity");

    Denied(
        () => firstNameField.SetRequired(
            fieldForm,
            false),
        "Cannot change published requirement");

    Denied(
        () => firstNameField.ChangeRules(
            fieldForm,
            "{}"),
        "Cannot change published rules");

    Denied(
        () => firstNameField.SetPrintVariables(
            fieldForm,
            "Changed",
            null),
        "Cannot change published EZCAD mapping");

    Denied(
        () => firstNameField.ClearPrintVariables(
            fieldForm),
        "Cannot clear published mapping");

    Denied(
        () => firstNameField.UpdateDefinition(
            fieldForm,
            "نام جدید",
            "Text",
            1,
            true,
            true),
        "Cannot edit published definition");

    // --------------------------------------------------
    // 14 - Revision and deep copy
    // --------------------------------------------------

    var fieldRevision = fieldForm.CreateRevision(
        fieldEditor);

    Check(
        fieldRevision.VersionNo == 2,
        "Form revision number incremented");

    Check(
        !fieldRevision.Published,
        "New revision starts as draft");

    Check(
        fieldRevision.Fields.Count ==
            fieldForm.Fields.Count,
        "Revision copies all fields");

    var revisedFirstName =
        fieldRevision.GetField("FirstName");

    Check(
        revisedFirstName.Id != firstNameField.Id,
        "Revision generates new field identity");

    Check(
        revisedFirstName.FormId == fieldRevision.Id,
        "Copied field linked to new form");

    Check(
        revisedFirstName.TenantId == fieldTenant,
        "Copied field preserves tenant");

    Check(
        revisedFirstName.Label == firstNameField.Label &&
        revisedFirstName.DataKind ==
            firstNameField.DataKind &&
        revisedFirstName.RulesJson ==
            firstNameField.RulesJson &&
        revisedFirstName.Required ==
            firstNameField.Required &&
        revisedFirstName.Sensitive ==
            firstNameField.Sensitive,
        "Revision preserves field definition");

    Check(
        revisedFirstName.FrontVariable ==
            firstNameField.FrontVariable &&
        revisedFirstName.BackVariable ==
            firstNameField.BackVariable,
        "Revision preserves EZCAD mapping");

    revisedFirstName.SetRequired(
        fieldRevision,
        false);

    Check(
        !revisedFirstName.Required &&
        firstNameField.Required,
        "Revision changes preserve original field");

    fieldRevision.RemoveField(
        revisedFirstName.Id);

    Check(
        !fieldRevision.HasField("FirstName") &&
        fieldForm.HasField("FirstName"),
        "Revision removal preserves original form");

    fieldRevision.AddField(
        "PartB",
        "بخش دوم",
        "Text",
        6);

    Check(
        fieldRevision.HasField("PartB") &&
        !fieldForm.HasField("PartB"),
        "Revision addition preserves original form");

    fieldRevision.Publish();

    Check(
        fieldRevision.Published &&
        fieldForm.Published,
        "Both published versions preserved");

    // --------------------------------------------------
    // 15 - Third revision
    // --------------------------------------------------

    var thirdFieldRevision =
        fieldRevision.CreateRevision(fieldEditor);

    Check(
        thirdFieldRevision.VersionNo == 3,
        "Third form revision created");

    Check(
        thirdFieldRevision.HasField("PartB") &&
        !thirdFieldRevision.HasField("FirstName"),
        "Third revision inherits latest definition");
}

// ======================================================
// END STEP 08
// ======================================================

// ======================================================
// STEP 09 - PRINTER CLIENT DOMAIN TESTS
// ======================================================

{
    var pcTenant = Guid.NewGuid();

    var pcManager = Guid.NewGuid();

    var pcSecondManager = Guid.NewGuid();

    // --------------------------------------------------
    // 01 - Create new client
    // --------------------------------------------------

    var pc = PrinterClient.Create(
        pcTenant,
        " BANK-PC-001 ",
        " SOUMA-SERVICE-001 ");

    Check(
        pc.Id != Guid.Empty,
        "Client database identity generated");

    Check(
        pc.ClientGuid != Guid.Empty,
        "Client installation identity generated");

    Check(
        pc.TenantId == pcTenant,
        "Client tenant assigned");

    Check(
        pc.MachineName == "BANK-PC-001",
        "Machine name trimmed");

    Check(
        pc.ServicePrincipal == "SOUMA-SERVICE-001",
        "Service principal trimmed");

    Check(
        !pc.Active,
        "New client starts inactive");

    Check(
        pc.ApprovedBy == null,
        "New client has no approver");

    Check(
        !pc.IsApproved(),
        "New client is unapproved");

    Check(
        !pc.IsOperational(),
        "New client is not operational");

    // --------------------------------------------------
    // 02 - Registration
    // --------------------------------------------------

    var installationId = Guid.NewGuid();

    var registeredPc = PrinterClient.Register(
        pcTenant,
        installationId,
        "BANK-PC-002",
        "SOUMA-SERVICE-002");

    Check(
        registeredPc.ClientGuid == installationId,
        "Existing installation identity preserved");

    Check(
        !registeredPc.IsOperational(),
        "Registered client requires approval");

    Denied(
        () => PrinterClient.Register(
            pcTenant,
            Guid.Empty,
            "BANK-PC-003",
            "SOUMA-SERVICE-003"),
        "Empty installation identity rejected");

    // --------------------------------------------------
    // 03 - Validation
    // --------------------------------------------------

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "",
            "SERVICE"),
        "Empty machine name rejected");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            " ",
            "SERVICE"),
        "Whitespace machine name rejected");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            new string('A', 151),
            "SERVICE"),
        "Machine name length enforced");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "BANK\nPC",
            "SERVICE"),
        "Machine name control character rejected");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "BANK-PC",
            ""),
        "Empty service principal rejected");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "BANK-PC",
            " "),
        "Whitespace service principal rejected");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "BANK-PC",
            new string('A', 451)),
        "Service principal length enforced");

    Denied(
        () => PrinterClient.Create(
            pcTenant,
            "BANK-PC",
            "SERVICE\nTEST"),
        "Service principal control character rejected");

    // --------------------------------------------------
    // 04 - Approval protection
    // --------------------------------------------------

    Denied(
        () => pc.Activate(),
        "Unapproved client activation rejected");

    Denied(
        () => pc.EnsureOperational(),
        "Unapproved client operation rejected");

    Denied(
        () => pc.Approve(Guid.Empty),
        "Empty approver rejected");

    Denied(
        () => pc.RevokeApproval(),
        "Cannot revoke missing approval");

    Denied(
        () => new Printer(
            pc,
            "P01",
            "Test Printer",
            "Virtual"),
        "Unapproved client cannot register printer");

    // --------------------------------------------------
    // 05 - Approve client
    // --------------------------------------------------

    pc.Approve(pcManager);

    Check(
        pc.Active,
        "Approved client activated");

    Check(
        pc.IsApproved(),
        "Client approval recorded");

    Check(
        pc.ApprovedBy == pcManager,
        "Approver identifier recorded");

    Check(
        pc.IsOperational(),
        "Approved client operational");

    pc.EnsureOperational();

    Check(
        true,
        "Operational client accepted");

    Denied(
        () => pc.Approve(pcSecondManager),
        "Duplicate client approval rejected");

    Check(
        pc.ApprovedBy == pcManager,
        "Duplicate approval preserves approver");

    // --------------------------------------------------
    // 06 - Printer relationship
    // --------------------------------------------------

    var clientPrinter = new Printer(
        pc,
        "PC-PRINTER-001",
        "Virtual Printer",
        "Virtual");

    Check(
        clientPrinter.ClientId == pc.Id,
        "Printer linked to client");

    Check(
        clientPrinter.TenantId == pc.TenantId,
        "Printer inherits client tenant");

    // --------------------------------------------------
    // 07 - Deactivate and reactivate
    // --------------------------------------------------

    pc.Deactivate();

    Check(
        !pc.Active,
        "Client deactivated");

    Check(
        pc.IsApproved(),
        "Deactivation preserves approval");

    Check(
        !pc.IsOperational(),
        "Inactive client not operational");

    Denied(
        () => pc.EnsureOperational(),
        "Inactive client operation rejected");

    Denied(
        () => new Printer(
            pc,
            "P02",
            "Test Printer",
            "Virtual"),
        "Inactive client cannot register printer");

    pc.Activate();

    Check(
        pc.IsOperational(),
        "Approved client reactivated");

    // --------------------------------------------------
    // 08 - Identity verification
    // --------------------------------------------------

    Check(
        pc.MatchesIdentity(
            pc.ClientGuid,
            "BANK-PC-001",
            "SOUMA-SERVICE-001"),
        "Matching client identity accepted");

    Check(
        pc.MatchesIdentity(
            pc.ClientGuid,
            "bank-pc-001",
            "SOUMA-SERVICE-001"),
        "Machine name comparison ignores case");

    Check(
        !pc.MatchesIdentity(
            Guid.NewGuid(),
            "BANK-PC-001",
            "SOUMA-SERVICE-001"),
        "Foreign installation rejected");

    Check(
        !pc.MatchesIdentity(
            Guid.Empty,
            "BANK-PC-001",
            "SOUMA-SERVICE-001"),
        "Empty identity rejected");

    Check(
        !pc.MatchesIdentity(
            pc.ClientGuid,
            "BANK-PC-999",
            "SOUMA-SERVICE-001"),
        "Different machine rejected");

    Check(
        !pc.MatchesIdentity(
            pc.ClientGuid,
            "BANK-PC-001",
            "OTHER-SERVICE"),
        "Different principal rejected");

    Denied(
        () => pc.EnsureIdentity(
            Guid.NewGuid(),
            pc.MachineName,
            pc.ServicePrincipal),
        "Identity mismatch exception");

    // --------------------------------------------------
    // 09 - Machine name change
    // --------------------------------------------------

    pc.ChangeMachineName("bank-pc-001");

    Check(
        pc.IsOperational(),
        "Equivalent machine name preserves approval");

    pc.ChangeMachineName("BANK-PC-010");

    Check(
        pc.MachineName == "BANK-PC-010",
        "Machine name changed");

    Check(
        !pc.IsApproved(),
        "Machine change revokes approval");

    Check(
        !pc.Active,
        "Machine change deactivates client");

    Denied(
        () => pc.Activate(),
        "Changed machine requires reapproval");

    pc.Approve(pcSecondManager);

    Check(
        pc.ApprovedBy == pcSecondManager,
        "Changed machine approved by new manager");

    // --------------------------------------------------
    // 10 - Service principal change
    // --------------------------------------------------

    pc.ChangeServicePrincipal(
        "SOUMA-SERVICE-010");

    Check(
        pc.ServicePrincipal == "SOUMA-SERVICE-010",
        "Service principal changed");

    Check(
        !pc.IsApproved(),
        "Principal change revokes approval");

    Check(
        !pc.IsOperational(),
        "Changed principal cannot operate");

    pc.Approve(pcManager);

    pc.ChangeServicePrincipal(
        "SOUMA-SERVICE-010");

    Check(
        pc.IsOperational(),
        "Unchanged principal preserves approval");

    // --------------------------------------------------
    // 11 - Atomic identity update
    // --------------------------------------------------

    var pcOriginalGuid = pc.ClientGuid;

    var pcOriginalMachine = pc.MachineName;

    var pcOriginalPrincipal = pc.ServicePrincipal;

    Denied(
        () => pc.UpdateIdentity(
            "NEW-MACHINE",
            ""),
        "Invalid identity update rejected");

    Check(
        pc.MachineName == pcOriginalMachine &&
        pc.ServicePrincipal == pcOriginalPrincipal,
        "Failed update preserves identity");

    Check(
        pc.IsOperational(),
        "Failed identity update preserves approval");

    pc.UpdateIdentity(
        "BANK-PC-020",
        "SOUMA-SERVICE-020");

    Check(
        pc.MachineName == "BANK-PC-020" &&
        pc.ServicePrincipal == "SOUMA-SERVICE-020",
        "Combined identity update successful");

    Check(
        pc.ClientGuid == pcOriginalGuid,
        "Identity update preserves installation ID");

    Check(
        !pc.IsOperational(),
        "Combined identity update requires approval");

    // --------------------------------------------------
    // 12 - Revoke approval
    // --------------------------------------------------

    pc.Approve(pcManager);

    pc.RevokeApproval();

    Check(
        pc.ApprovedBy == null,
        "Approval removed");

    Check(
        !pc.Active,
        "Revoked client deactivated");

    Check(
        !pc.IsOperational(),
        "Revoked client cannot operate");

    Denied(
        () => pc.Activate(),
        "Revoked client cannot reactivate");

    Denied(
        () => pc.RevokeApproval(),
        "Repeated revocation rejected");

    pc.Approve(pcSecondManager);

    Check(
        pc.IsOperational(),
        "Revoked client can be approved again");

    // --------------------------------------------------
    // 13 - Tenant isolation
    // --------------------------------------------------

    var otherPcTenant = Guid.NewGuid();

    var otherPc = PrinterClient.Create(
        otherPcTenant,
        "BANK-PC-020",
        "SOUMA-SERVICE-020");

    Check(
        otherPc.TenantId != pc.TenantId,
        "Clients belong to different tenants");

    Check(
        otherPc.ClientGuid != pc.ClientGuid,
        "Clients have independent installation IDs");

    Check(
        !otherPc.IsApproved(),
        "Approval not shared between tenants");

    // --------------------------------------------------
    // 14 - Maximum lengths
    // --------------------------------------------------

    var boundaryPc = PrinterClient.Create(
        pcTenant,
        new string('M', 150),
        new string('S', 450));

    Check(
        boundaryPc.MachineName.Length == 150,
        "Maximum machine name accepted");

    Check(
        boundaryPc.ServicePrincipal.Length == 450,
        "Maximum service principal accepted");
}

// ======================================================
// END STEP 09
// ======================================================
PrinterSpecs.Run(Check, Denied);
Console.WriteLine($"{passed} checks passed");
