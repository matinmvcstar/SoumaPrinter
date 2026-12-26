namespace SoumaPrinter;

public class PrintStatusHistory : TenantRow
{
    protected PrintStatusHistory() { }
    public PrintStatusHistory(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; set; }
    public Guid? AttemptId { get; set; }
    public byte? OldStatus { get; set; }
    public byte NewStatus { get; set; }
    public byte StepCode { get; set; }
    public string Actor { get; set; } = string.Empty;
}
