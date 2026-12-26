namespace SoumaPrinter;

public class StatusLabel : TenantRow
{
    protected StatusLabel() { }
    public StatusLabel(Guid tenant) : base(tenant) { }
    public string Category { get; set; } = string.Empty;
    public int Code { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Icon { get; set; }
}
