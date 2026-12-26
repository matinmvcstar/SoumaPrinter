using System.Text.Json;

namespace SoumaPrinter;

public class FormField : TenantRow
{
    private FormField() { } // EF Core

    public Guid FormId { get; private set; }

    public string FieldKey { get; private set; } = string.Empty;

    public string Label { get; private set; } = string.Empty;

    public string DataKind { get; private set; } = string.Empty;

    public int Position { get; private set; }

    public bool Required { get; private set; }

    public bool Sensitive { get; private set; }

    public string? RulesJson { get; private set; }

    public string? FrontVariable { get; private set; }

    public string? BackVariable { get; private set; }

    internal static FormField Create(
        FormVersion form,
        string fieldKey,
        string label,
        string dataKind,
        int position,
        bool required = false,
        bool sensitive = false,
        string? rulesJson = null,
        string? frontVariable = null,
        string? backVariable = null)
    {
        ArgumentNullException.ThrowIfNull(form);

        Require(!form.Published,
            "Cannot add fields to a published form.");

        return new FormField(
            form.TenantId!.Value,
            form.Id,
            fieldKey,
            label,
            dataKind,
            position,
            required,
            sensitive,
            rulesJson,
            frontVariable,
            backVariable);
    }

    private FormField(
        Guid tenant,
        Guid formId,
        string fieldKey,
        string label,
        string dataKind,
        int position,
        bool required,
        bool sensitive,
        string? rulesJson,
        string? frontVariable,
        string? backVariable)
        : base(tenant)
    {
        Require(formId != Guid.Empty,
            "Form identifier is required.");

        FormId = formId;

        FieldKey = ValidateFieldKey(fieldKey);

        Label = ValidateText(label, 150, nameof(Label));

        DataKind = ValidateDataKind(dataKind);

        Position = ValidatePosition(position);

        Required = required;

        Sensitive = sensitive;

        RulesJson = ValidateRules(rulesJson);

        FrontVariable = ValidateVariable(frontVariable);

        BackVariable = ValidateVariable(backVariable);
    }

    public void UpdateDefinition(
        FormVersion form,
        string label,
        string dataKind,
        int position,
        bool required,
        bool sensitive,
        string? rulesJson = null)
    {
        EnsureEditable(form);

        var validLabel = ValidateText(
            label, 150, nameof(Label));

        var validDataKind = ValidateDataKind(dataKind);

        var validPosition = ValidatePosition(position);

        var validRules = ValidateRules(rulesJson);

        Label = validLabel;
        DataKind = validDataKind;
        Position = validPosition;
        Required = required;
        Sensitive = sensitive;
        RulesJson = validRules;
    }

    public void ChangePosition(
        FormVersion form,
        int position)
    {
        EnsureEditable(form);

        Position = ValidatePosition(position);
    }

    public void SetPrintVariables(
        FormVersion form,
        string? frontVariable,
        string? backVariable)
    {
        EnsureEditable(form);

        var front = ValidateVariable(frontVariable);

        var back = ValidateVariable(backVariable);

        FrontVariable = front;
        BackVariable = back;
    }

    public void ClearPrintVariables(FormVersion form)
    {
        EnsureEditable(form);

        FrontVariable = null;
        BackVariable = null;
    }

    public void ChangeRules(
        FormVersion form,
        string? rulesJson)
    {
        EnsureEditable(form);

        RulesJson = ValidateRules(rulesJson);
    }

    public void SetRequired(
        FormVersion form,
        bool required)
    {
        EnsureEditable(form);

        Required = required;
    }

    public void SetSensitive(
        FormVersion form,
        bool sensitive)
    {
        EnsureEditable(form);

        Sensitive = sensitive;
    }

    internal FormField CopyToRevision(
        FormVersion source,
        FormVersion target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);

        RequireTenant(source, target);

        Require(source.Id == FormId,
            "Source form mismatch.");

        Require(source.Published,
            "Source form must be published.");

        Require(!target.Published,
            "Target form must be a draft.");

        Require(source.ModelId == target.ModelId,
            "Card model mismatch.");

        Require(target.VersionNo == source.VersionNo + 1,
            "Invalid target form version.");

        return Create(
            target,
            FieldKey,
            Label,
            DataKind,
            Position,
            Required,
            Sensitive,
            RulesJson,
            FrontVariable,
            BackVariable);
    }

    public bool HasFrontVariable()
    {
        return !string.IsNullOrWhiteSpace(FrontVariable);
    }

    public bool HasBackVariable()
    {
        return !string.IsNullOrWhiteSpace(BackVariable);
    }

    public bool IsPrintable()
    {
        return HasFrontVariable() || HasBackVariable();
    }

    private void EnsureEditable(FormVersion form)
    {
        ArgumentNullException.ThrowIfNull(form);

        RequireTenant(form);

        Require(form.Id == FormId,
            "Field does not belong to this form.");

        Require(!form.Published,
            "Published form fields cannot be modified.");
    }

    private static string ValidateFieldKey(string value)
    {
        var key = ValidateText(
            value, 80, nameof(FieldKey));

        Require(
            char.IsAsciiLetter(key[0]) || key[0] == '_',
            "Invalid field key starting character.");

        Require(
            key.All(c =>
                char.IsAsciiLetterOrDigit(c) || c == '_'),
            "Field key contains invalid characters.");

        return key;
    }

    private static string ValidateDataKind(string value)
    {
        var kind = ValidateText(
            value, 40, nameof(DataKind));

        Require(
            kind.All(c =>
                char.IsAsciiLetterOrDigit(c) || c == '_'),
            "Invalid field data kind.");

        return kind;
    }

    private static int ValidatePosition(int position)
    {
        Require(position >= 0,
            "Field position cannot be negative.");

        return position;
    }

    private static string? ValidateVariable(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return ValidateText(
            value, 120, "EZCAD variable");
    }

    private static string? ValidateRules(string? rulesJson)
    {
        if (string.IsNullOrWhiteSpace(rulesJson))
            return null;

        try
        {
            using var document = JsonDocument.Parse(
                rulesJson,
                new JsonDocumentOptions
                {
                    AllowDuplicateProperties = false
                });

            Require(
                document.RootElement.ValueKind ==
                    JsonValueKind.Object,
                "Field rules must be a JSON object.");

            return rulesJson;
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "Invalid field rules JSON.");
        }
    }

    private static string ValidateText(
        string value,
        int maxLength,
        string fieldName)
    {
        Require(
            !string.IsNullOrWhiteSpace(value),
            $"{fieldName} is required.");

        var trimmed = value.Trim();

        Require(
            trimmed.Length <= maxLength,
            $"{fieldName} exceeds maximum length.");

        Require(
            !trimmed.Any(char.IsControl),
            $"{fieldName} contains invalid characters.");

        return trimmed;
    }
}