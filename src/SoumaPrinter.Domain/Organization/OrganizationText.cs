namespace SoumaPrinter;

internal static class OrganizationText
{
    // Match the existing Regions / Branches storage limits. Keep codes as text.
    internal static string Code(string value) => Required(value, 40, "code");
    internal static string Title(string value) => Required(value, 120, "title");

    private static string Required(string value, int limit, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Missing {field}.");

        var trimmed = value.Trim();
        if (trimmed.Length > limit || trimmed.Any(char.IsControl))
            throw new InvalidOperationException($"Invalid {field}.");

        return trimmed;
    }
}
