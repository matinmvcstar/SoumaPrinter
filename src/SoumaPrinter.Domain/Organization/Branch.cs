namespace SoumaPrinter;

public class Branch : TenantRow
{
    private Branch() { } // EF Core

    internal Branch(Region region, string code, string title)
        : base(region.TenantId ?? throw new InvalidOperationException("A branch requires a tenant."))
    {
        Require(region.Id != Guid.Empty, "A branch requires a region.");
        RegionId = region.Id;
        Code = OrganizationText.Code(code);
        Rename(title);
    }

    public Guid RegionId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;

    public void Rename(string title) => Title = OrganizationText.Title(title);

    public void MoveTo(Region region)
    {
        ArgumentNullException.ThrowIfNull(region);
        RequireTenant(region);
        Require(region.Id != Guid.Empty, "A branch requires a region.");
        RegionId = region.Id;
    }
}
