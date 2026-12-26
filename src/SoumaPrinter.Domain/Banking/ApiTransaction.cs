namespace SoumaPrinter;

public class ApiTransaction : TenantRow
{
    protected ApiTransaction() { }
    public ApiTransaction(Guid tenant) : base(tenant) { }
    public Guid ContractId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid CorrelationId { get; set; }
    public string Operation { get; set; } = string.Empty;
    public int? HttpCode { get; set; }
    public string? BankCode { get; set; }
    public int? ElapsedMs { get; set; }
    public bool Success { get; set; }
}
