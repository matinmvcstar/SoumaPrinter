namespace SoumaPrinter;

/// <summary>Tenant-defined card category. Issuance and replacement belong to RequestType.</summary>
public class CardType : TenantRow
{
    private CardType() { } // EF Core

    public CardType(Guid tenantId, string code, string title) : base(tenantId)
    {
        Code = Validate(code, 50, nameof(Code));
        Rename(title);
    }

    // Keep the original API code stable, including case and leading zeros.
    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;

    public void Rename(string title) => Title = Validate(title, 100, nameof(Title));

    private static string Validate(string value, int maxLength, string field)
    {
        Require(!string.IsNullOrWhiteSpace(value), $"CardType.{field} is required.");
        var trimmed = value.Trim();
        Require(trimmed.Length <= maxLength && !trimmed.Any(char.IsControl),
            $"Invalid CardType.{field}.");
        return trimmed;
    }
}
