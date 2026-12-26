using System.Globalization;
namespace SoumaPrinter;

public record JobPlan(CardModel Model, FormVersion Form, EzCadJob Front, EzCadJob? Back)
{
    public void Check(Guid tenant)
    {
        if (Model.TenantId != tenant || !Model.Active || !Enum.IsDefined(Model.PreviewMode) ||
            Form.TenantId != tenant || Form.ModelId != Model.Id || !Form.Published)
            throw new InvalidOperationException("Invalid model or form");
        Front.EnsureEligible(Model, "F");
        Back?.EnsureEligible(Model, "B");
    }
}
public record OrderSource(Branch Branch, ApiContract Contract, CardType Card, RequestType Request, Priority Priority, PrintBatch? Batch = null);
public record DeviceResult(bool Front, bool Back, bool Encoded, bool Ejected);

public partial class PrintOrder
{
    public static PrintOrder Create(string request, string item, OrderSource source, JobPlan job, Guid? previewApproval = null)
    {
        var tenant = source.Branch.TenantId!.Value;
        job.Check(tenant);
        var order = new PrintOrder(tenant, request, item);
        order.RequireTenant(source.Contract, source.Card, source.Request, source.Priority);
        if (source.Batch != null)
        {
            order.RequireTenant(source.Batch);
            Require(source.Batch.SourceId == source.Contract.SourceId, "Batch source mismatch");
        }
        Require(previewApproval != Guid.Empty, "Invalid preview approver");
        Require(source.Contract.SourceId != Guid.Empty, "Source missing");
        order.BranchId = source.Branch.Id;
        order.SourceId = source.Contract.SourceId;
        order.ContractId = source.Contract.Id;
        order.BatchId = source.Batch?.Id;
        order.CardTypeId = source.Card.Id;
        order.RequestTypeId = source.Request.Id;
        order.PriorityId = source.Priority.Id;
        order.Weight = source.Priority.Weight;
        order.ModelId = job.Model.Id;
        order.FormId = job.Form.Id;
        order.FrontJobId = job.Front.Id;
        order.BackJobId = job.Back?.Id;
        order.PreviewApprovedBy = previewApproval;
        order.Status = job.Model.PreviewMode == CardPreviewMode.ApprovalRequired && !previewApproval.HasValue
            ? PrintState.Ready : PrintState.Queued;
        return order;
    }
    private static (string, string) LocalStamp(DateTime utc)
    {
        var t = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time"));
        var c = new PersianCalendar();
        return (FormattableString.Invariant($"{c.GetYear(t):0000}{c.GetMonth(t):00}{c.GetDayOfMonth(t):00}"), t.ToString("HHmmss", CultureInfo.InvariantCulture));
    }
    public PrintAttempt Begin(Printer printer, PrinterStatus state, JobPlan job, DateTime now)
    {
        RequireTenant(printer, state);
        job.Check(TenantId!.Value);
        Require(job.Front.Id == FrontJobId && job.Back?.Id == BackJobId && job.Form.Id == FormId && job.Model.Id == ModelId, "Snapshot mismatch");
        Require(job.Model.PreviewMode != CardPreviewMode.ApprovalRequired ||
            PreviewApprovedBy.GetValueOrDefault() != Guid.Empty, "Preview not confirmed");
        Require(Status == PrintState.Queued && (PrinterId == null || PrinterId == printer.Id) && !(ScheduledUtc > now), "Not eligible");
        Require(BackJobId == null || printer.Duplex, "Duplex unsupported");
        printer.EnsureOrderBranchAllowed(this);
        printer.EnsureOrderModelAllowed(this, job.Model);
        state.Begin(printer, now);
        PrinterId = printer.Id;
        CurrentStep = 10;
        Status = PrintState.Printing;
        (StartDate, StartTime) = LocalStamp(now);
        return new PrintAttempt(this, state, now, printer.TimeoutSeconds);
    }
    public BankOutbox? Record(PrintAttempt attempt, PrinterStatus state, ApiContract contract, DateTime now, byte step, DeviceResult? result = null)
    {
        RequireTenant(attempt, state, contract);
        Require(Status == PrintState.Printing && attempt.OrderId == Id && attempt.PrinterId == PrinterId && state.PrinterId == PrinterId
            && attempt.FinishedUtc == null && contract.Id == ContractId, "Wrong attempt");
        Require(step is >= 10 and <= 100 && step % 10 == 0, "Unknown step");
        bool restart = attempt.BootId != state.BootId || state.Mode == QueueMode.Review;
        bool timeout = now >= attempt.DeadlineUtc;
        if (!restart && !timeout)
        {
            CurrentStep = step;
            state.Step(step);
            attempt.Advance(step);
            if (result == null) return null;
        }
        bool success = !restart && !timeout && step == 100 && result is { Front: true, Encoded: true, Ejected: true } && (BackJobId == null || result.Back);
        Status = restart ? PrintState.NeedsReview : timeout ? PrintState.Timeout : success ? PrintState.Completed : PrintState.NeedsReview;
        (EndDate, EndTime) = LocalStamp(now);
        DurationMs = Math.Max(0, (long)(now - attempt.CreatedUtc).TotalMilliseconds);
        attempt.Close(Status, now);
        state.Finish(success);
        if (!success) return null;
        FrontStatus = EncodeStatus = CardOutputStatus = 2;
        BackStatus = BackJobId == null ? (byte)5 : (byte)2;
        if (!contract.SendResults) return null;
        BankStatus = BankState.Pending;
        return new BankOutbox(this, now);
    }
    public void RegisterBankResult(BankOutbox delivery, BankState outcome)
    {
        RequireTenant(delivery);
        Require(delivery.OrderId == Id && Status == PrintState.Completed && BankStatus is not (BankState.Acknowledged or BankState.NotRequired), "Bank delivery closed");
        Require(outcome is BankState.Acknowledged or BankState.Rejected or BankState.NeedsReview or BankState.ConnectionFailed, "Invalid bank result");
        BankStatus = outcome;
    }
}
public partial class PrintAttempt
{
    internal PrintAttempt(PrintOrder order, PrinterStatus state, DateTime start, int seconds) : this(order.TenantId!.Value)
    {
        OrderId = order.Id; PrinterId = state.PrinterId; BootId = state.BootId;
        CreatedUtc = start; DeadlineUtc = start.AddSeconds(seconds); CurrentStep = 10;
    }
    internal void Advance(byte step) => CurrentStep = step;
    internal void Close(PrintState result, DateTime now) { Outcome = (byte)result; FinishedUtc = now; }
}
public partial class BankOutbox
{
    internal BankOutbox(PrintOrder order, DateTime now) : this(order.TenantId!.Value)
    {
        OrderId = order.Id; NextTryUtc = now;
    }
}
