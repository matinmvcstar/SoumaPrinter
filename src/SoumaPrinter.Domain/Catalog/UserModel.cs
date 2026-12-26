namespace SoumaPrinter;

public class UserModel : TenantRow
{
    protected UserModel() { }
    public UserModel(Guid tenant) : base(tenant) { }
    public Guid UserId { get; set; }
    public Guid ModelId { get; set; }
}
