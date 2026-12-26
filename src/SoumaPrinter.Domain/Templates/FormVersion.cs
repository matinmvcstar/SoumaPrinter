using System.Text.Json;

namespace SoumaPrinter;

public class FormVersion : TenantRow
{
    private readonly List<FormField> _fields = new();

    private FormVersion() { } // EF Core

    public Guid ModelId { get; private set; }

    public int VersionNo { get; private set; }

    public string LayoutJson { get; private set; } = string.Empty;

    public Guid CreatedBy { get; private set; }

    public bool Published { get; private set; }

    public IReadOnlyCollection<FormField> Fields
        => _fields.AsReadOnly();

    public static FormVersion Create(
        CardModel model,
        string layoutJson,
        Guid creator)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new FormVersion(
            model.TenantId!.Value,
            model.Id,
            1,
            layoutJson,
            creator);
    }

    private FormVersion(
        Guid tenant,
        Guid modelId,
        int version,
        string layoutJson,
        Guid creator)
        : base(tenant)
    {
        Require(
            modelId != Guid.Empty,
            "Card model is required.");

        Require(
            creator != Guid.Empty,
            "Creator is required.");

        Require(
            version > 0,
            "Invalid form version.");

        ModelId = modelId;
        VersionNo = version;
        CreatedBy = creator;

        ChangeLayout(layoutJson);
    }

    public void ChangeLayout(string layoutJson)
    {
        EnsureDraft();

        ValidateLayout(layoutJson);

        LayoutJson = layoutJson;
    }

    public FormField AddField(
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
        EnsureDraft();

        var field = FormField.Create(
            this,
            fieldKey,
            label,
            dataKind,
            position,
            required,
            sensitive,
            rulesJson,
            frontVariable,
            backVariable);

        Require(
            !HasField(field.FieldKey),
            $"Field '{field.FieldKey}' already exists.");

        _fields.Add(field);

        return field;
    }

    public void RemoveField(Guid fieldId)
    {
        EnsureDraft();

        var field = GetField(fieldId);

        _fields.Remove(field);
    }

    public FormField GetField(Guid fieldId)
    {
        Require(
            fieldId != Guid.Empty,
            "Field identifier is required.");

        var field = _fields.FirstOrDefault(
            x => x.Id == fieldId);

        return field
            ?? throw new InvalidOperationException(
                "Form field not found.");
    }

    public FormField GetField(string fieldKey)
    {
        Require(
            !string.IsNullOrWhiteSpace(fieldKey),
            "Field key is required.");

        var key = fieldKey.Trim();

        var field = _fields.FirstOrDefault(
            x => string.Equals(
                x.FieldKey,
                key,
                StringComparison.OrdinalIgnoreCase));

        return field
            ?? throw new InvalidOperationException(
                $"Field '{key}' not found.");
    }

    public bool HasField(string fieldKey)
    {
        if (string.IsNullOrWhiteSpace(fieldKey))
            return false;

        var key = fieldKey.Trim();

        return _fields.Any(
            x => string.Equals(
                x.FieldKey,
                key,
                StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<FormField> GetOrderedFields()
    {
        return _fields
            .OrderBy(x => x.Position)
            .ThenBy(
                x => x.FieldKey,
                StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<FormField> GetRequiredFields()
    {
        return GetOrderedFields()
            .Where(x => x.Required)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<FormField> GetSensitiveFields()
    {
        return GetOrderedFields()
            .Where(x => x.Sensitive)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<FormField> GetPrintableFields()
    {
        return GetOrderedFields()
            .Where(x => x.IsPrintable())
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<FormField> GetFrontFields()
    {
        return GetOrderedFields()
            .Where(x => x.HasFrontVariable())
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<FormField> GetBackFields()
    {
        return GetOrderedFields()
            .Where(x => x.HasBackVariable())
            .ToList()
            .AsReadOnly();
    }

    public void Publish()
    {
        EnsureDraft();

        ValidateLayout(LayoutJson);

        ValidateFields();

        Published = true;
    }

    public FormVersion CreateRevision(Guid creator)
    {
        Require(
            Published,
            "Publish the draft before starting another revision.");

        Require(
            VersionNo < int.MaxValue,
            "Form version limit reached.");

        var revision = new FormVersion(
            TenantId!.Value,
            ModelId,
            VersionNo + 1,
            LayoutJson,
            creator);

        foreach (var field in _fields)
        {
            var copiedField = field.CopyToRevision(
                this,
                revision);

            revision._fields.Add(copiedField);
        }

        return revision;
    }

    private void EnsureDraft()
    {
        Require(
            !Published,
            "Published forms cannot be modified.");
    }

    private void ValidateFields()
    {
        var fieldKeys = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var field in _fields)
        {
            RequireTenant(field);

            Require(
                field.FormId == Id,
                "Field belongs to another form.");

            Require(
                fieldKeys.Add(field.FieldKey),
                "Duplicate field key detected.");
        }
    }

    private static void ValidateLayout(string layout)
    {
        Require(
            !string.IsNullOrWhiteSpace(layout),
            "Layout required.");

        try
        {
            using var doc = JsonDocument.Parse(
                layout,
                new JsonDocumentOptions
                {
                    AllowDuplicateProperties = false
                });

            Require(
                doc.RootElement.ValueKind ==
                    JsonValueKind.Object,
                "Layout must be a JSON object.");
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "Invalid form layout JSON.");
        }
    }
}