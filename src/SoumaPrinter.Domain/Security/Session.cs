namespace SoumaPrinter;

public class Session : TenantRow
{
    protected Session() { }
    public Session(Guid tenant) : base(tenant) { }
    public Guid UserId { get; set; }
    public byte[] TokenHash { get; set; } = [];
    public string IpAddress { get; set; } = string.Empty;
    public string? Machine { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
