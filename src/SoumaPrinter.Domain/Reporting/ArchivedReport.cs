namespace SoumaPrinter;

public class ArchivedReport : TenantRow
{
    protected ArchivedReport() { }
    public ArchivedReport(Guid tenant) : base(tenant) { }
    public Guid ReportId { get; set; }
    public string FromDate { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public byte[] EncryptedFile { get; set; } = [];
    public string KeyRef { get; set; } = string.Empty;
    public byte[] FileHash { get; set; } = [];
    public Guid? CreatedBy { get; set; }
}
