namespace SoumaPrinter;

public class License : TenantRow
{
    protected License() { }
    public License(Guid tenant) : base(tenant) { }
    public Guid PrinterId { get; set; }
    public byte[] SignedPayload { get; set; } = [];
    public DateTime ValidFrom { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
