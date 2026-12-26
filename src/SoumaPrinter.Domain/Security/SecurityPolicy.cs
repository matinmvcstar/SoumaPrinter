namespace SoumaPrinter;

public class SecurityPolicy : TenantRow
{
    protected SecurityPolicy() { }
    public SecurityPolicy(Guid tenant) : base(tenant) { }
    public int MinLength { get; set; }
    public int MaxFailures { get; set; }
    public int LockMinutes { get; set; }
    public int IdleMinutes { get; set; }
    public int MaxSessions { get; set; }
    public string? Rules { get; set; }
}
