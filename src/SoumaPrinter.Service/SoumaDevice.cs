#if SOUMA_X86
using Machine = Souma.PersoMachine;

namespace SoumaPrinter;

// The vendor API holds global state. All operations belong to one device thread.
internal sealed class SoumaDevice : IDisposable
{
    private readonly int owner = Environment.CurrentManagedThreadId;
    private bool connected;

    public static void VerifyBindings()
    {
        Delegate[] bindings = [
            (Action<string>)Souma.Path.SetDataFolder,
            (Func<bool>)Souma.Preparation.IsInitilized,
            (Func<bool>)Machine.IsConnected,
            (Func<bool>)Machine.IsDisabled,
            (Func<bool>)Machine.Lock,
            (Func<string,bool>)Machine.Unlock,
            (Action<string>)Machine.Sequence.SetEzcadFile,
            (Action<string[],string[]>)Machine.Sequence.Print,
            (Action<bool,bool,bool,string,string,string,bool>)Machine.Sequence.MagnetEncode
        ];
        Console.WriteLine($"Souma {typeof(Machine).Assembly.GetName().Version}: {bindings.Length} SDK bindings resolved.");
    }

    public void Connect(string folder)
    {
        CheckThread();
        if (!Path.IsPathFullyQualified(folder) || !Directory.Exists(folder))
            throw new DirectoryNotFoundException("Invalid SDK data folder.");
        Souma.Path.SetDataFolder(Path.GetFullPath(folder));
        if (!Souma.Preparation.IsInitilized()) Souma.Preparation.InitialVariables();
        Machine.Disconnect();
        connected = true;
        Machine.Connect();
        EnsureConnected();
    }

    public (bool Ready, bool Locked, PrinterSensors Sensors) Read(Printer printer)
    {
        EnsureConnected();
        if (printer.HasSerialNumber() && Machine.GetSerialNumber()?.Trim() != printer.SerialNumber)
            throw new InvalidOperationException("Device serial mismatch.");
        bool encoder = Machine.FeederEncoder.IsDetected();
        bool turner = Machine.Turner.IsDetected();
        var sensors = new PrinterSensors(
            EncoderHasCard: encoder ? Machine.FeederEncoder.GetHasCardInside().ToString() switch
            {
                "INSIDE_ENCODER" => true,
                "NONE" => false,
                _ => null
            } : null,
            TurnerHasCard: turner ? Machine.Turner.GetHasCard() : null,
            RejectBinFull: encoder ? Machine.FeederEncoder.GetIsRejectBoxFull() : null);
        return (Machine.IsReady() && encoder && (!printer.Duplex || turner) &&
            Machine.Laser.Controller.IsDetected() && sensors.RejectBinFull != true, Machine.IsDisabled(), sensors);
    }

    public void SetLock(bool locked, string? activation)
    {
        EnsureConnected();
        if (Machine.IsDisabled() == locked) return;
        if (locked) Machine.Lock();
        else if (string.IsNullOrEmpty(activation) || !Machine.Unlock(activation))
            throw new InvalidOperationException("Device unlock refused.");
        if (Machine.IsDisabled() != locked) throw new InvalidOperationException("Lock state unconfirmed.");
    }

    // Only the assigned and verified EZD may be materialized. The SDK requires a path.
    public void Print(Printer printer, PrintOrder order, PrintAttempt attempt, PrinterStatus status,
        CardModel model, EzCadJob job, ReadOnlySpan<byte> key, string[] front, string[] back,
        string track2, string privateFolder)
    {
        EnsureConnected();
        printer.EnsureEnabledForPrinting();
        printer.EnsureOrderBranchAllowed(order);
        printer.EnsureOrderModelAllowed(order, model);
        if (printer.Id != status.PrinterId || !status.IsOnline(DateTime.UtcNow) ||
            status.Mode is not (QueueMode.Printing or QueueMode.Stopping) ||
            job.Id != order.FrontJobId || order.BackJobId.HasValue || back.Length != 0 ||
            front.Length == 0 || string.IsNullOrWhiteSpace(track2) || Machine.IsDisabled())
            throw new InvalidOperationException("Incompatible or inactive single-job order.");
        var version = typeof(Machine).Assembly.GetName().Version!.ToString();
        job.UseForOrder(order, attempt, status, model, version, DateTime.UtcNow, key, (bytes, id) =>
        {
            var path = Path.Combine(privateFolder, Guid.NewGuid().ToString("N") + ".ezd");
            using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write,
                FileShare.Read | FileShare.Delete, 4096, FileOptions.DeleteOnClose);
            file.Write(bytes);
            file.Flush();
            Machine.Sequence.SetEzcadFile(path);
            Machine.Sequence.MagnetEncode(false, true, false, "", track2, "", true);
            Machine.Sequence.Print(front, back);
        });
    }

    private void CheckThread()
    {
        if (Environment.CurrentManagedThreadId != owner) throw new InvalidOperationException("Wrong SDK thread.");
    }
    private void EnsureConnected()
    {
        CheckThread();
        if (!connected || !Machine.IsConnected()) throw new InvalidOperationException("Device offline.");
    }
    public void Dispose()
    {
        CheckThread();
        if (connected) Machine.Disconnect();
        connected = false;
    }
}
#endif

