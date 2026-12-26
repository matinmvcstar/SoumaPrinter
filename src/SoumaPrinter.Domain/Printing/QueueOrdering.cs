namespace SoumaPrinter;

public static class QueueOrdering
{
    // The caller supplies eligible orders for one printer. This query does not reserve them.
    public static IOrderedQueryable<PrintOrder> ByPrintPriority(
        this IQueryable<PrintOrder> orders, Guid tenantId)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant required.", nameof(tenantId));

        return orders.Where(o => o.TenantId == tenantId && o.Status == PrintState.Queued)
            .OrderByDescending(o => o.Weight)
            .ThenBy(o => o.CreatedUtc)
            .ThenBy(o => o.Id);
    }
}
