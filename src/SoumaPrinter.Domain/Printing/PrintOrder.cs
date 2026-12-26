namespace SoumaPrinter;

public partial class PrintOrder : TenantRow
{
    private PrintOrder() { }
    private PrintOrder(Guid tenant, string request, string item) : base(tenant)
    {
        Require(!string.IsNullOrWhiteSpace(request) && request.Length <= 96, "Request reference");
        Require(!string.IsNullOrWhiteSpace(item) && item.Length <= 96, "Item reference");
        RequestRef = request.Trim(); ItemRef = item.Trim();
    }
    public string RequestRef { get; private set; } = "";
    public string ItemRef { get; private set; } = "";
    public Guid? PrinterId { get; private set; }
    public PrintState Status { get; private set; }
    public BankState BankStatus { get; private set; } = BankState.NotRequired;
    public int CurrentStep { get; private set; }
    public int Weight { get; private set; }
    public int IssueNo { get; private set; }
    public string? StartDate { get; private set; }
    public string? StartTime { get; private set; }
    public string? EndDate { get; private set; }
    public string? EndTime { get; private set; }
    public byte[] Stamp { get; private set; } = [];

    public Guid OrderKey { get; private set; } = Guid.NewGuid();
    public Guid BranchId { get; private set; }
    public Guid SourceId { get; private set; }
    public Guid ContractId { get; private set; }
    public Guid? BatchId { get; private set; }
    public Guid? OriginalOrderId { get; private set; }
    public string? ReservationRef { get; private set; }
    public Guid ModelId { get; private set; }
    public Guid CardTypeId { get; private set; }
    public Guid RequestTypeId { get; private set; }
    public Guid PriorityId { get; private set; }
    public Guid FormId { get; private set; }
    public Guid FrontJobId { get; private set; }
    public Guid? BackJobId { get; private set; }
    public Guid? PreviewApprovedBy { get; private set; }
    public Guid? CreatedBy { get; private set; }
    public DateTime? ScheduledUtc { get; private set; }
    public byte EncodeStatus { get; private set; }
    public byte FrontStatus { get; private set; }
    public byte BackStatus { get; private set; }
    public byte CardOutputStatus { get; private set; }
    public string? LastFour { get; private set; }
    public long? DurationMs { get; private set; }
}
