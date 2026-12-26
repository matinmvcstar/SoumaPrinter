namespace SoumaPrinter;

public class ErrorLog : TenantRow
{
    protected ErrorLog() { }
    public ErrorLog(Guid tenant) : base(tenant) { }
    public Guid? PrinterId { get; set; }
    public Guid? AttemptId { get; set; }
    public Guid? ErrorId { get; set; }
    public string? DeviceCode { get; set; }
    public string? Details { get; set; }
    public Guid? ResolvedBy { get; set; }
    public DateTime? ResolvedUtc { get; set; }
}
