namespace SoumaPrinter;

/// <summary>One card model assigned to a printer in the same tenant.</summary>
public class PrinterModel : TenantRow
{
    private PrinterModel() { } // EF Core

    public Guid PrinterId { get; private set; }
    public Guid ModelId { get; private set; }

    internal PrinterModel(Printer printer, CardModel model) : base(printer.TenantId!.Value)
    {
        RequireTenant(model);
        Require(printer.Id != Guid.Empty && model.Id != Guid.Empty, "Printer and card model required.");
        Require(model.Active, "Inactive card model cannot be assigned.");
        PrinterId = printer.Id;
        ModelId = model.Id;
    }
}
