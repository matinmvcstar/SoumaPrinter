namespace SoumaPrinter;

public partial class ReprintRequest
{
    public ReprintRequest(PrintOrder original, Guid actor, string reason) : this(original.TenantId!.Value)
    {
        Require(original.Status is PrintState.Completed or PrintState.Rejected, "Resolve physical outcome first");
        Require(actor != Guid.Empty && !string.IsNullOrWhiteSpace(reason) && reason.Length <= 300, "Invalid request");
        OrderId = original.Id;
        RequestedBy = actor;
        Reason = reason.Trim();
    }
    // Application layer must authorize the manager before calling.
    public void Decide(Guid manager, bool approve, DateTime now)
    {
        Require(manager != Guid.Empty && Decision == null, "Already decided or missing manager");
        ApprovedBy = manager; Decision = approve ? "Y" : "N"; DecidedUtc = now;
    }
    public PrintOrder Redeem(PrintOrder original, JobPlan job)
    {
        RequireTenant(original);
        Require(OrderId == original.Id && Decision == "Y" && NewOrderId == null, "Approval not available");
        var copy = original.Reissue(job);
        NewOrderId = copy.Id;
        return copy;
    }
}
public partial class PrintOrder
{
    internal PrintOrder Reissue(JobPlan plan)
    {
        plan.Check(TenantId!.Value);
        Require(Status is PrintState.Completed or PrintState.Rejected, "Unresolved order");
        Require(plan.Model.Id == ModelId && plan.Form.Id == FormId && plan.Front.Id == FrontJobId && plan.Back?.Id == BackJobId, "Wrong templates");
        return new PrintOrder(TenantId.Value, RequestRef, ItemRef)
        {
            OriginalOrderId = Id,
            IssueNo = checked(IssueNo + 1),
            Weight = Weight,
            BranchId = BranchId,
            SourceId = SourceId,
            ContractId = ContractId,
            BatchId = BatchId,
            ModelId = ModelId,
            CardTypeId = CardTypeId,
            RequestTypeId = RequestTypeId,
            PriorityId = PriorityId,
            FormId = FormId,
            FrontJobId = FrontJobId,
            BackJobId = BackJobId,
            CreatedBy = CreatedBy,
            Status = plan.Model.PreviewMode == CardPreviewMode.ApprovalRequired ? PrintState.Ready : PrintState.Queued
        };
    }
    public void ConfirmPreview(Guid actor)
    {
        Require(Status == PrintState.Ready && PreviewApprovedBy == null && actor != Guid.Empty, "Not waiting for preview");
        PreviewApprovedBy = actor;
        Status = PrintState.Queued;
    }

    public void RequirePreviewIfNeeded(CardModel model)
    {
        RequireTenant(model);
        Require(model.Id == ModelId && Status == PrintState.Queued, "Wrong model or order state");
        if (model.PreviewMode == CardPreviewMode.ApprovalRequired && PreviewApprovedBy == null)
            Status = PrintState.Ready;
    }
}
