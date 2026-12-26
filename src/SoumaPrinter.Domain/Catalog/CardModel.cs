namespace SoumaPrinter;

public enum CardPreviewMode : byte
{
    Disabled = 0,
    PreviewOnly = 1,
    ApprovalRequired = 2
}

public class CardModel : TenantRow
{
    private CardModel() { } // EF Core

    public CardModel(Guid tenantId, string code, string title,
        CardPreviewMode previewMode = CardPreviewMode.Disabled) : base(tenantId)
    {
        Code = Validate(code, 50, nameof(Code));
        Rename(title);
        SetPreviewMode(previewMode);
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public bool Active { get; private set; } = true;
    public CardPreviewMode PreviewMode { get; private set; }

    public void Rename(string title) => Title = Validate(title, 150, nameof(Title));
    public void Activate() => Active = true;
    public void Deactivate() => Active = false;

    public void SetPreviewMode(CardPreviewMode mode)
    {
        Require(Enum.IsDefined(mode), "Unknown card preview mode.");
        PreviewMode = mode;
    }

    public JobPlan CreatePlan(FormVersion form, EzCadJob front, EzCadJob? back = null)
    {
        var plan = new JobPlan(this, form, front, back);
        plan.Check(TenantId!.Value);
        return plan;
    }

    private static string Validate(string value, int maxLength, string field)
    {
        Require(!string.IsNullOrWhiteSpace(value), $"CardModel.{field} is required.");
        var trimmed = value.Trim();
        Require(trimmed.Length <= maxLength && !trimmed.Any(char.IsControl),
            $"Invalid CardModel.{field}.");
        return trimmed;
    }
}
