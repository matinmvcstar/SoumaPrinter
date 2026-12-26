namespace SoumaPrinter;

public partial class Printer
{
    private readonly List<PrinterBranch> _branches = [];
    public IReadOnlyCollection<PrinterBranch> Branches => _branches.AsReadOnly();

    public PrinterBranch AssignBranch(Branch branch) => AssignBranches([branch])[0];

    public IReadOnlyList<PrinterBranch> AssignBranches(IEnumerable<Branch> branches)
    {
        ArgumentNullException.ThrowIfNull(branches);
        var ids = _branches.Select(x => x.BranchId).ToHashSet();
        var pending = new List<PrinterBranch>();
        foreach (var branch in branches)
        {
            ArgumentNullException.ThrowIfNull(branch);
            Require(ids.Add(branch.Id), "Duplicate branch assignment.");
            pending.Add(new PrinterBranch(this, branch));
        }

        Require(pending.Count > 0, "Select at least one branch.");
        _branches.AddRange(pending);
        return pending.AsReadOnly();
    }

    public bool HasAnyBranch() => _branches.Count != 0;
    public int GetBranchCount() => _branches.Count;
    public IReadOnlyList<Guid> GetBranchIds() => _branches.Select(x => x.BranchId).ToList().AsReadOnly();
    public bool HasBranch(Branch branch) =>
        branch != null && TenantId == branch.TenantId && HasBranch(branch.Id);
    public bool HasBranch(Guid branchId) =>
        branchId != Guid.Empty && _branches.Any(x => x.BranchId == branchId && x.BelongsToPrinter(this));

    public PrinterBranch GetBranchAssignment(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        RequireTenant(branch);
        return GetBranchAssignment(branch.Id);
    }

    public PrinterBranch GetBranchAssignment(Guid branchId) =>
        _branches.SingleOrDefault(x => x.BranchId == branchId && x.BelongsToPrinter(this))
        ?? throw new InvalidOperationException("Branch not assigned.");

    // Delete the returned row explicitly in the same unit of work (restricted FK).
    public PrinterBranch RemoveBranch(Branch branch) => RemoveBranch(GetBranchAssignment(branch).BranchId);

    public PrinterBranch RemoveBranch(Guid branchId)
    {
        var link = GetBranchAssignment(branchId);
        _branches.Remove(link);
        return link;
    }

    public void EnsureBranchAssigned(Branch branch) => Require(HasBranch(branch), "Branch not assigned.");
    public void EnsureBranchAssigned(Guid branchId) => Require(HasBranch(branchId), "Branch not assigned.");
    public bool SupportsOrderBranch(PrintOrder order) =>
        order != null && TenantId == order.TenantId && HasBranch(order.BranchId);
    public void EnsureOrderBranchAllowed(PrintOrder order) =>
        Require(SupportsOrderBranch(order), "Order branch is not assigned to this printer.");
}
