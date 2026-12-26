namespace SoumaPrinter;

public partial class PrintAttempt : TenantRow
{
    protected PrintAttempt() { }
    internal PrintAttempt(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; private set; }
    public Guid PrinterId { get; private set; }
    public Guid AttemptKey { get; private set; } = Guid.NewGuid();
    public Guid BootId { get; private set; }
    public DateTime DeadlineUtc { get; private set; }
    public DateTime? FinishedUtc { get; private set; }
    public byte? Outcome { get; private set; }
    public byte CurrentStep { get; private set; }
    public string? ErrorCode { get; private set; }
}
