namespace SoumaPrinter;

public class PrintBatch : TenantRow
{
    protected PrintBatch() { }
    public PrintBatch(Guid tenant) : base(tenant) { }
    public Guid SourceId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public bool Paused { get; set; }
    public bool StopOnError { get; set; } = true;
}
