namespace SoumaPrinter;

public record QueueCounts(int Printers, int Waiting, int Completed, int Review);
public interface IQueueStore
{
    Task<IReadOnlyList<PrinterStatus>> Devices(Guid tenant, Guid[] ids, CancellationToken cancel);
    Task<QueueCounts> Read(Guid tenant, CancellationToken cancel);
    Task Save(IReadOnlyList<PrinterCommand> commands, CancellationToken cancel);
}
