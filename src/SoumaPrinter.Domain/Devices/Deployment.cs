namespace SoumaPrinter;

public class Deployment : TenantRow
{
    protected Deployment() { }
    public Deployment(Guid tenant) : base(tenant) { }
    public Guid PackageId { get; set; }
    public Guid ClientId { get; set; }
    public Guid AppliedBy { get; set; }
    public string ResultCode { get; set; } = string.Empty;
}
