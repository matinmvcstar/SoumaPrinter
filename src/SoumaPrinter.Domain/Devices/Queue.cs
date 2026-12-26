namespace SoumaPrinter;

public enum QueueMode : byte { Stopped, Running, Waiting, Printing, Stopping, Paused, Error, Review, Disconnected }
public enum Control { Start, Stop, Pause, Resume, Lock, Unlock }

public partial class PrinterStatus
{
    private void CheckSession(Printer printer, DateTime utc)
    {
        RequireTenant(printer);
        Require(printer.Id == PrinterId && printer.Active && LicenseValid, "Inactive or unlicensed printer");
        Require(IsOnline(utc), "Stale device");
    }
    private void Check(Printer printer, DateTime utc)
    {
        CheckSession(printer, utc);
        printer.EnsureEnabledForPrinting();
        Require(DeviceReady, "Printer not ready.");
    }

    public void ObserveHardwareLock(Printer printer)
    {
        RequireTenant(printer);
        Require(printer.Id == PrinterId, "Wrong printer.");
        if (!printer.Locked || Running) Apply(printer, Control.Lock, DateTime.UtcNow);
    }

    internal void Apply(Printer printer, Control command, DateTime utc)
    {
        if (command == Control.Unlock)
        {
            CheckSession(printer, utc);
            Require(!Running && Mode == QueueMode.Stopped, "Stop the queue before unlocking.");
            printer.SetLock(false);
            return;
        }
        if (command is Control.Start or Control.Resume)
        {
            Check(printer, utc);
            Require(command == Control.Resume ? Mode == QueueMode.Paused : Mode == QueueMode.Stopped, "Cannot start");
            Running = true;
            QueueStatus = (byte)QueueMode.Waiting;
            return;
        }
        if (command == Control.Pause)
        {
            Require(Running && Mode is QueueMode.Waiting or QueueMode.Running or QueueMode.Printing, "Cannot pause.");
            Running = false;
            if (Mode != QueueMode.Printing) QueueStatus = (byte)QueueMode.Paused;
            return;
        }
        Require(command is Control.Stop or Control.Lock, "Unknown control.");
        if (command == Control.Lock) printer.SetLock(true);
        Running = false;
        if (Mode is QueueMode.Review or QueueMode.Error or QueueMode.Disconnected) return;
        QueueStatus = (byte)(Mode is QueueMode.Printing or QueueMode.Stopping ? QueueMode.Stopping :
            QueueMode.Stopped);
    }
    internal void Begin(Printer printer, DateTime utc)
    {
        Check(printer, utc);
        Require(Running && Mode == QueueMode.Waiting, "Queue not accepting orders");
        QueueStatus = (byte)QueueMode.Printing;
        CurrentStep = 10;
    }
    internal void Step(byte step) => CurrentStep = step;
    internal void Finish(bool success)
    {
        bool pauseAfterCard = !Running && Mode == QueueMode.Printing;
        Running &= success && DeviceReady && LicenseValid;
        if (success) CurrentStep = 0;
        QueueStatus = (byte)(!success ? QueueMode.Review : Running ? QueueMode.Waiting :
            pauseAfterCard ? QueueMode.Paused : QueueMode.Stopped);
    }
}


