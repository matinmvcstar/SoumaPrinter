namespace SoumaPrinter;

public class AccessRule : TenantRow
{
    protected AccessRule() { }
    public AccessRule(Guid tenant) : base(tenant) { }
    public Guid UserId { get; set; }
    public string? NetworkRange { get; set; }
    public string? MachineIdentity { get; set; }
}
