namespace SoumaPrinter;

/// <summary>A region belongs to the ABP tenant that owns its branches.</summary>
public class Region : TenantRow
{
    private Region() { } // EF Core

    public Region(Guid tenantId, string code, string title) : base(tenantId)
    {
        Code = OrganizationText.Code(code);
        Rename(title);
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;

    public void Rename(string title) => Title = OrganizationText.Title(title);

    public Branch AddBranch(string code, string title) => new(this, code, title);
}
