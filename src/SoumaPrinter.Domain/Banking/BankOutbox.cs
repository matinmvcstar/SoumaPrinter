namespace SoumaPrinter;

public partial class BankOutbox : TenantRow
{
    protected BankOutbox() { }
    internal BankOutbox(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; private set; }
    public Guid DeliveryKey { get; private set; } = Guid.NewGuid();
    public DateTime? NextTryUtc { get; private set; }
    public DateTime? LeaseUntilUtc { get; private set; }
    public string? ResponseRef { get; private set; }
    public DateTime? ConfirmedUtc { get; private set; }
}
