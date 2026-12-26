namespace SoumaPrinter;

public class Priority : TenantRow
{
    private Priority() { } // EF Core

    public Priority(Guid tenantId, string code, string title, int weight) : base(tenantId)
    {
        Code = Validate(code, 40, nameof(Code));
        Rename(title);
        ChangeWeight(weight);
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public int Weight { get; private set; }

    public void Rename(string title) => Title = Validate(title, 100, nameof(Title));

    // PrintOrder snapshots this value at creation. Reweighting affects future orders.
    public void ChangeWeight(int weight) => Weight = weight;

    private static string Validate(string value, int maxLength, string field)
    {
        Require(!string.IsNullOrWhiteSpace(value), $"Priority.{field} is required.");
        var trimmed = value.Trim();
        Require(trimmed.Length <= maxLength && !trimmed.Any(char.IsControl),
            $"Invalid Priority.{field}.");
        return trimmed;
    }
}
