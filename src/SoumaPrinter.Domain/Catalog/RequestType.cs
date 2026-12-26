namespace SoumaPrinter;

/// <summary>Tenant-defined issuance reason, independent of card category and print retries.</summary>
public class RequestType : TenantRow
{
    private RequestType() { } // EF Core

    public RequestType(Guid tenantId, string code, string title) : base(tenantId)
    {
        Code = Validate(code, 50, nameof(Code));
        Rename(title);
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;

    public void Rename(string title) => Title = Validate(title, 100, nameof(Title));

    private static string Validate(string value, int maxLength, string field)
    {
        Require(!string.IsNullOrWhiteSpace(value), $"RequestType.{field} is required.");
        var trimmed = value.Trim();
        Require(trimmed.Length <= maxLength && !trimmed.Any(char.IsControl),
            $"Invalid RequestType.{field}.");
        return trimmed;
    }
}
