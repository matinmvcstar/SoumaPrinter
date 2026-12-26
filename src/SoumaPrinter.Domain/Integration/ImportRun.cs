namespace SoumaPrinter;

public class ImportRun : TenantRow
{
    protected ImportRun() { }
    public ImportRun(Guid tenant) : base(tenant) { }
    public Guid ContractId { get; set; }
    public string? SourceReference { get; set; }
    public int Accepted { get; set; }
    public int Rejected { get; set; }
    public DateTime? FinishedUtc { get; set; }
}
