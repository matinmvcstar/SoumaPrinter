namespace SoumaPrinter;

public class ReportDefinition : TenantRow
{
    protected ReportDefinition() { }
    public ReportDefinition(Guid tenant) : base(tenant) { }
    public string Title { get; set; } = string.Empty;
    public string LayoutJson { get; set; } = string.Empty;
    public string? ScheduleCode { get; set; }
    public Guid CreatedBy { get; set; }
}
