using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
namespace SoumaPrinter;



// Tenant and operator are taken from the authenticated ABP scope, never from a browser DTO.
public sealed class PrintQueue(IQueueStore store, ICurrentTenant tenant, Volo.Abp.Users.ICurrentUser user,
    IUnitOfWorkManager units, Volo.Abp.Authorization.Permissions.IPermissionChecker permissions) : ITransientDependency
{
    private Guid Tenant => tenant.Id ?? throw new InvalidOperationException("Tenant required");
    public async Task<QueueCounts> ReadAsync(CancellationToken cancel = default)
    {
        if (!await permissions.IsGrantedAsync("Souma.Monitor")) throw new UnauthorizedAccessException();
        using var unit = units.Begin();
        var result = await store.Read(Tenant, cancel);
        await unit.CompleteAsync(cancel);
        return result;
    }
    public async Task<Guid> SendAsync(Guid[] selected, Control control, Guid group, CancellationToken cancel = default)
    {
        var actor = user.Id ?? throw new UnauthorizedAccessException();
        var permission = control is Control.Lock or Control.Unlock ? "Souma.Lock" : "Souma.Control";
        if (!await permissions.IsGrantedAsync(permission)) throw new UnauthorizedAccessException();
        var ids = selected.Distinct().ToArray();
        if (ids.Length == 0 || group == Guid.Empty) throw new ArgumentException("Devices and request ID required");
        using var unit = units.Begin(requiresNew: true, isTransactional: true);
        var states = await store.Devices(Tenant, ids, cancel);
        if (states.Count != ids.Length || states.Any(s => s.TenantId != Tenant)) throw new UnauthorizedAccessException();
        var now = DateTime.UtcNow;
        await store.Save(states.Select(s => new PrinterCommand(s, control, group, actor, now)).ToList(), cancel);
        await unit.CompleteAsync(cancel);
        return group;
    }
}
public class QueuePermissions : Volo.Abp.Authorization.Permissions.PermissionDefinitionProvider
{
    public override void Define(Volo.Abp.Authorization.Permissions.IPermissionDefinitionContext context)
    {
        var group = context.AddGroup("Souma");
        foreach (var name in new[] { "Souma.Control", "Souma.Lock", "Souma.Monitor", "Souma.Printers", "Souma.ReprintApproval" })
            group.AddPermission(name, multiTenancySide: MultiTenancySides.Tenant);
    }
}


