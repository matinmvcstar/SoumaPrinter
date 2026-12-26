namespace SoumaPrinter;

public class PrintTransfer : TenantRow
{
    protected PrintTransfer() { }
    public PrintTransfer(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; set; }
    public Guid FromPrinterId { get; set; }
    public Guid ToPrinterId { get; set; }
    public Guid ActorId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
