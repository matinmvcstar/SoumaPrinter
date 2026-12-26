namespace SoumaPrinter;

public class SoftwarePackage : TenantRow
{
    protected SoftwarePackage() { }
    public SoftwarePackage(Guid tenant) : base(tenant) { }
    public string VersionCode { get; set; } = string.Empty;
    public string Component { get; set; } = string.Empty;
    public byte[] PackageHash { get; set; } = [];
    public byte[] Signature { get; set; } = [];
    public string PackageRef { get; set; } = string.Empty;
}
