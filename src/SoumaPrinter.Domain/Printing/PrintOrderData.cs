namespace SoumaPrinter;

public class PrintOrderData : TenantRow
{
    protected PrintOrderData() { }
    public PrintOrderData(Guid tenant) : base(tenant) { }
    public Guid OrderId { get; set; }
    public string KeyRef { get; set; } = string.Empty;
    public byte[]? FirstName { get; set; }
    public byte[]? LastName { get; set; }
    public byte[]? PanNo { get; set; }
    public byte[]? ExpDate { get; set; }
    public byte[]? PartA { get; set; }
    public byte[]? PartB { get; set; }
    public byte[]? PartC { get; set; }
    public byte[]? PartD { get; set; }
    public byte[]? OptionalText { get; set; }
    public byte[]? DynamicFields { get; set; }
    public DateTime PurgeAfterUtc { get; set; }
}
