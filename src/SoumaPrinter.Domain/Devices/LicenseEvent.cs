namespace SoumaPrinter;

public class LicenseEvent : TenantRow
{
    protected LicenseEvent() { }
    public LicenseEvent(Guid tenant) : base(tenant) { }
    public Guid PrinterId { get; set; }
    public Guid? LicenseId { get; set; }
    public Guid? UserId { get; set; }
    public string EventCode { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
