namespace SoumaPrinter;

public class ApiContract : TenantRow
{
    protected ApiContract() { }
    public ApiContract(Guid tenant) : base(tenant) { }
    public Guid SourceId { get; set; }
    public int VersionNo { get; set; }
    public string Protocol { get; set; } = string.Empty;
    public string? DeliveryMode { get; set; }
    public string ConfigJson { get; set; } = string.Empty;
    public bool SendResults { get; set; } = true;
    public bool AllowOffline { get; set; }
    public int? PollSeconds { get; set; }
}
