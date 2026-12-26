namespace SoumaPrinter;

public partial class ReprintRequest : TenantRow
{
    protected ReprintRequest() { }
    internal ReprintRequest(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; private set; }
    public Guid RequestedBy { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string? Decision { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public DateTime? DecidedUtc { get; private set; }
    public Guid? NewOrderId { get; private set; }
}
