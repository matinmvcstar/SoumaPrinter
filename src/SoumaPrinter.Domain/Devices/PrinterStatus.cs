using System.Text.Json;

namespace SoumaPrinter;

// Null means that the service cannot report the sensor, not that it is clear.
public sealed record PrinterSensors(
    bool? FeederHasCards = null,
    bool? EncoderHasCard = null,
    bool? TurnerHasCard = null,
    bool? RejectBinFull = null,
    bool? LaserReady = null);

public partial class PrinterStatus : TenantRow
{
    public const int HeartbeatTimeoutSeconds = 30;

    private PrinterStatus() { } // EF Core

    public PrinterStatus(Printer printer)
        : base(printer?.TenantId ?? throw new InvalidOperationException("Printer tenant required."))
    {
        Require(printer.Id != Guid.Empty, "Printer required.");
        PrinterId = printer.Id;
    }

    public Guid PrinterId { get; private set; }
    public Guid BootId { get; private set; } = Guid.NewGuid();
    public DateTime? HeartbeatUtc { get; private set; }
    public bool Running { get; private set; }
    public byte QueueStatus { get; private set; }
    public QueueMode Mode => (QueueMode)QueueStatus;
    public bool DeviceReady { get; private set; }
    public bool LicenseValid { get; private set; }
    public byte CurrentStep { get; private set; }
    public string? ServiceVersion { get; private set; }
    public string? SensorsJson { get; private set; }
    public string? LastError { get; private set; }
    public byte[] Stamp { get; private set; } = [];

    public PrinterSensors? ReadSensors() =>
        SensorsJson == null ? null : JsonSerializer.Deserialize<PrinterSensors>(SensorsJson);

    public bool IsOnline(DateTime utc) =>
        HeartbeatUtc is DateTime last && utc >= last &&
        utc - last < TimeSpan.FromSeconds(HeartbeatTimeoutSeconds);

    public bool CanAcceptOrder(DateTime utc) =>
        IsOnline(utc) && Running && Mode == QueueMode.Waiting &&
        DeviceReady && LicenseValid && LastError == null;

    // utc is the trusted receipt time. SQL datetime2 may materialize as Unspecified.
    public void Heartbeat(Guid boot, DateTime utc, bool ready, bool licensed,
        string? serviceVersion = null, PrinterSensors? sensors = null, string? errorCode = null)
    {
        Require(boot != Guid.Empty && boot == BootId, "Stale heartbeat.");
        Require(utc.Kind == DateTimeKind.Utc && (HeartbeatUtc == null || utc >= HeartbeatUtc),
            "Expected nondecreasing UTC receipt time.");
        var version = serviceVersion?.Trim();
        Require(version == null || (version.Length is > 0 and <= 50 &&
            version.All(c => c is >= '!' and <= '~')), "Invalid service version.");
        Require(errorCode == null || (errorCode.Length is > 0 and <= 80 &&
            errorCode.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.')),
            "Expected device error code.");
        var json = sensors == null ? null : JsonSerializer.Serialize(sensors);

        // A delayed report must not resume a queue if the timeout poll was missed.
        if (HeartbeatUtc.HasValue && !IsOnline(utc))
            Interrupt();

        HeartbeatUtc = utc;
        ServiceVersion = version ?? ServiceVersion;
        SensorsJson = json;
        DeviceReady = ready && errorCode == null;
        LicenseValid = licensed;
        if (Mode == QueueMode.Disconnected) QueueStatus = (byte)QueueMode.Stopped;

        if (errorCode != null)
        {
            LastError = errorCode;
            Interrupt();
            if (Mode != QueueMode.Review) QueueStatus = (byte)QueueMode.Error;
        }
        else if (Running && Mode == QueueMode.Waiting && (!DeviceReady || !licensed))
        {
            Running = false;
            QueueStatus = (byte)QueueMode.Stopped;
        }
    }

    public bool ExpireHeartbeat(DateTime utc)
    {
        Require(utc.Kind == DateTimeKind.Utc, "UTC time required.");
        if (HeartbeatUtc is not DateTime last || utc < last || IsOnline(utc)) return false;
        Restart();
        if (Mode == QueueMode.Stopped) QueueStatus = (byte)QueueMode.Disconnected;
        return true;
    }

    public void AcknowledgeError(Guid boot, Guid operatorId, DateTime utc)
    {
        Require(boot == BootId && operatorId != Guid.Empty, "Current session and operator required.");
        Require(Mode == QueueMode.Error && LastError != null, "No idle device error to acknowledge.");
        Require(utc.Kind == DateTimeKind.Utc && IsOnline(utc) && DeviceReady && LicenseValid,
            "Device recovery not confirmed.");
        LastError = null;
        QueueStatus = (byte)QueueMode.Stopped;
    }

    private void Interrupt()
    {
        Running = false;
        if (Mode is QueueMode.Printing or QueueMode.Stopping or QueueMode.Review)
            QueueStatus = (byte)QueueMode.Review;
        else if (Mode != QueueMode.Error)
            QueueStatus = (byte)QueueMode.Stopped;
    }

    public void Restart()
    {
        Interrupt();
        BootId = Guid.NewGuid();
        DeviceReady = LicenseValid = false;
        HeartbeatUtc = null;
        ServiceVersion = SensorsJson = null;
        if (Mode != QueueMode.Review) CurrentStep = 0;
    }
}
