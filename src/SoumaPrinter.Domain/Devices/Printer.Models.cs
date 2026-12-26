namespace SoumaPrinter;

public partial class Printer
{
    private readonly List<PrinterModel> _models = [];
    public IReadOnlyCollection<PrinterModel> Models => _models.AsReadOnly();

    public bool HasModel(Guid modelId) =>
        modelId != Guid.Empty && _models.Any(x =>
            x.TenantId == TenantId && x.PrinterId == Id && x.ModelId == modelId);

    public PrinterModel AssignModel(CardModel model) => AssignModels([model])[0];

    public IReadOnlyList<PrinterModel> AssignModels(IEnumerable<CardModel> models)
    {
        ArgumentNullException.ThrowIfNull(models);
        var ids = _models.Select(x => x.ModelId).ToHashSet();
        var pending = new List<PrinterModel>();
        foreach (var model in models)
        {
            ArgumentNullException.ThrowIfNull(model);
            Require(ids.Add(model.Id), "Duplicate card model assignment.");
            pending.Add(new PrinterModel(this, model));
        }

        // Do not change the aggregate until the entire batch has passed validation.
        Require(pending.Count > 0, "Select at least one card model.");
        _models.AddRange(pending);
        return pending.AsReadOnly();
    }

    // Delete the returned link explicitly in the same unit of work (restricted FK).
    public PrinterModel RemoveModel(CardModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        RequireTenant(model);
        var link = _models.SingleOrDefault(x => x.ModelId == model.Id)
            ?? throw new InvalidOperationException("Card model is not assigned.");
        _models.Remove(link);
        return link;
    }

    public bool SupportsOrderModel(PrintOrder order, CardModel model)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(model);
        return TenantId == order.TenantId && TenantId == model.TenantId &&
               model.Active && order.ModelId == model.Id && HasModel(model.Id);
    }

    public void EnsureOrderModelAllowed(PrintOrder order, CardModel model) =>
        Require(SupportsOrderModel(order, model), "Order card model is not allowed on this printer.");
}
