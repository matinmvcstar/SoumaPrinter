namespace SoumaPrinter;

public class OperatorReview : TenantRow
{
    protected OperatorReview() { }
    public OperatorReview(Guid tenant) : base(tenant) { }
    public Guid AttemptId { get; set; }
    public Guid ReviewedBy { get; set; }
    public string Resolution { get; set; } = string.Empty;
    public string? Note { get; set; }
}
