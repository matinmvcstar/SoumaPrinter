namespace SoumaPrinter;

public class DataSource : TenantRow
{
    protected DataSource() { }
    public DataSource(Guid tenant) : base(tenant) { }
    public string Title { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string? SecretRef { get; set; }
    public bool Active { get; set; } = true;
}
