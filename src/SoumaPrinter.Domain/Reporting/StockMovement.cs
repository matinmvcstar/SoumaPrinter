namespace SoumaPrinter;

public class StockMovement : TenantRow
{
    protected StockMovement() { }
    public StockMovement(Guid tenant) : base(tenant) { }
    public Guid BranchId { get; set; }
    public Guid? PrinterId { get; set; }
    public Guid? OrderId { get; set; }
    public int Quantity { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public Guid ActorId { get; set; }
}
