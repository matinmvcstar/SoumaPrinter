namespace SoumaPrinter;

public class ErrorCatalog : TenantRow
{
    protected ErrorCatalog() { }
    public ErrorCatalog(Guid tenant) : base(tenant) { }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public byte Severity { get; set; }
    public string? Guidance { get; set; }
    public bool RequiresManager { get; set; }
}
