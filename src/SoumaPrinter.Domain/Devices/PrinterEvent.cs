namespace SoumaPrinter;

public class PrinterEvent : TenantRow
{
    protected PrinterEvent() { }
    public PrinterEvent(Guid tenant) : base(tenant) { }
    public Guid PrinterId { get; set; }
    public string EventCode { get; set; } = string.Empty;
    public string? Details { get; set; }
}
