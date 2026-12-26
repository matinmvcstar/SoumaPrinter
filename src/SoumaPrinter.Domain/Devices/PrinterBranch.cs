namespace SoumaPrinter;

public class PrinterBranch : TenantRow
{
    private PrinterBranch() { } // EF Core

    public Guid PrinterId { get; private set; }
    public Guid BranchId { get; private set; }

    internal PrinterBranch(Printer printer, Branch branch) : base(printer.TenantId!.Value)
    {
        RequireTenant(branch);
        Require(printer.Id != Guid.Empty && branch.Id != Guid.Empty, "Printer and branch required.");
        PrinterId = printer.Id;
        BranchId = branch.Id;
    }

    public bool BelongsToPrinter(Printer printer) =>
        printer != null && TenantId == printer.TenantId && PrinterId == printer.Id;

    public bool BelongsToBranch(Branch branch) =>
        branch != null && TenantId == branch.TenantId && BranchId == branch.Id;

    public bool Matches(Printer printer, Branch branch) =>
        BelongsToPrinter(printer) && BelongsToBranch(branch);

    public void EnsurePrinter(Printer printer) => Require(BelongsToPrinter(printer), "Wrong printer.");
    public void EnsureBranch(Branch branch) => Require(BelongsToBranch(branch), "Wrong branch.");
    public void EnsureAssignment(Printer printer, Branch branch) =>
        Require(Matches(printer, branch), "Wrong printer or branch.");

    public bool MatchesOrder(PrintOrder order) =>
        order != null && TenantId == order.TenantId && BranchId == order.BranchId;

    public void EnsureOrderBranch(PrintOrder order) =>
        Require(MatchesOrder(order), "Order branch mismatch.");
}
