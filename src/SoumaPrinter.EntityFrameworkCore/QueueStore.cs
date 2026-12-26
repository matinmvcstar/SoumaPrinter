using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.DependencyInjection;
namespace SoumaPrinter;

public sealed class QueueStore(IDbContextProvider<SoumaDbContext> provider) : IQueueStore, ITransientDependency
{
    public async Task<IReadOnlyList<PrinterStatus>> Devices(Guid tenant, Guid[] ids, CancellationToken cancel)
        => await (await provider.GetDbContextAsync()).Set<PrinterStatus>().AsNoTracking()
            .Where(s => s.TenantId == tenant && ids.Contains(s.PrinterId)).ToListAsync(cancel);
    public async Task<QueueCounts> Read(Guid tenant, CancellationToken cancel)
    {
        var db = await provider.GetDbContextAsync();
        int devices = await db.Printers.CountAsync(x => x.TenantId == tenant, cancel);
        var counts = await db.PrintOrders.Where(x => x.TenantId == tenant).GroupBy(x => x.Status)
            .Select(g => new { State = g.Key, Total = g.Count() }).ToDictionaryAsync(x => x.State, x => x.Total, cancel);
        return new(devices, counts.GetValueOrDefault(PrintState.Queued), counts.GetValueOrDefault(PrintState.Completed),
            counts.GetValueOrDefault(PrintState.NeedsReview) + counts.GetValueOrDefault(PrintState.Timeout));
    }
    public async Task Save(IReadOnlyList<PrinterCommand> commands, CancellationToken cancel)
    {
        var db = await provider.GetDbContextAsync();
        var first = commands.First();
        var prior = await db.Set<PrinterCommand>().Where(c => c.TenantId == first.TenantId && c.GroupKey == first.GroupKey).ToListAsync(cancel);
        if (prior.Count != 0)
        {
            if (prior.Count == commands.Count && prior.All(p => commands.Any(c => c.PrinterId == p.PrinterId && c.CommandType == p.CommandType && c.CreatedBy == p.CreatedBy))) return;
            throw new InvalidOperationException("Group ID reused with different command");
        }
        db.AddRange(commands);
        await db.SaveChangesAsync(cancel);
    }
}
