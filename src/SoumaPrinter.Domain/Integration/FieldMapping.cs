namespace SoumaPrinter;

public class FieldMapping : TenantRow
{
    protected FieldMapping() { }
    public FieldMapping(Guid tenant) : base(tenant) { }
    public Guid ContractId { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string ExternalKey { get; set; } = string.Empty;
    public string InternalKey { get; set; } = string.Empty;
    public string? RuleJson { get; set; }
}
