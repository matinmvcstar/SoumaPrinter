using System.Text.Json;

namespace SoumaPrinter;

public partial class Printer : TenantRow
{
    public const int MinimumTimeoutSeconds = 1;
    public const int MaximumTimeoutSeconds = 60;
    public const int DefaultTimeoutSeconds = 60;

    private Printer() { } // EF Core

    public Guid ClientId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string HardwareModel { get; private set; } = string.Empty;
    public string? SerialNumber { get; private set; }
    public string? DongleSerial { get; private set; }
    public bool Active { get; private set; } = true;
    public bool Locked { get; private set; } = true;
    public bool Duplex { get; private set; } = true;
    public int TimeoutSeconds { get; private set; } = DefaultTimeoutSeconds;
    public string? SdkVersion { get; private set; }
    public string? SettingsJson { get; private set; }

    public Printer(PrinterClient client, string code, string title, string model,
        int seconds = DefaultTimeoutSeconds, bool duplex = true)
        : base(client?.TenantId ?? throw new InvalidOperationException("Client tenant required."))
    {
        client.EnsureOperational();
        ClientId = client.Id;
        Code = Text(code, 60, nameof(Code));
        Rename(title);
        HardwareModel = Text(model, 100, nameof(HardwareModel));
        TimeoutSeconds = Timeout(seconds);
        Duplex = duplex;
    }

    public void Rename(string title) => Title = Text(title, 150, nameof(Title));

    public void ChangeHardwareModel(PrinterStatus state, string hardwareModel)
    {
        EnsureConfigurable(state);
        var value = Text(hardwareModel, 100, nameof(HardwareModel));
        if (HardwareModel == value) return;
        HardwareModel = value;
        state.Restart();
    }

    public void SetHardwareIdentity(PrinterStatus state, string? serial, string? dongle)
    {
        EnsureConfigurable(state);
        var deviceId = Optional(serial, 100, nameof(SerialNumber));
        var dongleId = Optional(dongle, 100, nameof(DongleSerial));
        if (SerialNumber == deviceId && DongleSerial == dongleId) return;
        SerialNumber = deviceId;
        DongleSerial = dongleId;
        // Discard readiness, license and outstanding commands for the previous hardware.
        state.Restart();
    }

    public bool HasSerialNumber() => !string.IsNullOrWhiteSpace(SerialNumber);
    public bool HasDongleSerial() => !string.IsNullOrWhiteSpace(DongleSerial);
    public bool MatchesHardwareIdentity(string? serial, string? dongle) =>
        (HasSerialNumber() || HasDongleSerial()) &&
        (!HasSerialNumber() || SerialNumber == serial?.Trim()) &&
        (!HasDongleSerial() || DongleSerial == dongle?.Trim());

    public void EnsureHardwareIdentity(string? serial, string? dongle) =>
        Require(MatchesHardwareIdentity(serial, dongle), "Printer hardware identity mismatch.");

    public bool BelongsToClient(PrinterClient client) =>
        client != null && ClientId == client.Id && TenantId == client.TenantId;

    public void EnsureClient(PrinterClient client) =>
        Require(BelongsToClient(client), "Wrong printer client.");

    public void EnsureClientOperational(PrinterClient client)
    {
        EnsureClient(client);
        client.EnsureOperational();
        EnsureEnabledForPrinting();
    }

    public void Activate(PrinterClient client)
    {
        EnsureClient(client);
        client.EnsureOperational();
        if (Active) return;
        Active = true;
        Locked = true;
    }

    public void Deactivate(PrinterStatus state)
    {
        EnsureStopped(state);
        Active = false;
        Locked = true;
        state.Restart();
    }

    internal void SetLock(bool locked)
    {
        Require(locked || Active, "Inactive printer cannot be unlocked.");
        Locked = locked;
    }

    public bool IsEnabledForPrinting() => Active && !Locked;
    public void EnsureEnabledForPrinting() =>
        Require(IsEnabledForPrinting(), "Printer inactive or locked.");

    public void ChangeTimeout(PrinterStatus state, int seconds)
    {
        EnsureConfigurable(state);
        TimeoutSeconds = Timeout(seconds);
    }

    public void SetDuplex(PrinterStatus state, bool duplex)
    {
        EnsureConfigurable(state);
        Duplex = duplex;
    }

    public bool SupportsDuplex() => Duplex;
    public void EnsureDuplexSupported() => Require(Duplex, "Duplex unsupported.");

    public void SetSdkVersion(PrinterStatus state, string? sdkVersion)
    {
        EnsureConfigurable(state);
        var value = Optional(sdkVersion, 50, nameof(SdkVersion));
        Require(value == null || value.All(char.IsAscii), "ASCII SDK version required.");
        if (SdkVersion == value) return;
        SdkVersion = value;
        state.Restart();
    }

    public bool HasSettings() => !string.IsNullOrWhiteSpace(SettingsJson);
    public void ClearSettings(PrinterStatus state) => ChangeSettings(state, null);

    public void ChangeSettings(PrinterStatus state, string? settingsJson)
    {
        EnsureConfigurable(state);
        if (string.IsNullOrWhiteSpace(settingsJson)) settingsJson = null;
        if (SettingsJson == settingsJson) return;
        if (settingsJson != null)
        {
            try
            {
                using var doc = JsonDocument.Parse(settingsJson,
                    new JsonDocumentOptions { AllowDuplicateProperties = false, MaxDepth = 32 });
                Require(doc.RootElement.ValueKind == JsonValueKind.Object, "Settings must be an object.");
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("Invalid printer settings JSON.");
            }
        }
        SettingsJson = settingsJson;
        state.Restart();
    }

    private void EnsureStopped(PrinterStatus state)
    {
        ArgumentNullException.ThrowIfNull(state);
        RequireTenant(state);
        Require(state.PrinterId == Id, "Wrong printer status.");
        Require(!state.Running && state.Mode == QueueMode.Stopped, "Stop the queue first.");
    }

    private void EnsureConfigurable(PrinterStatus state)
    {
        EnsureStopped(state);
        Require(Locked, "Lock printer before changing configuration.");
    }

    private static int Timeout(int seconds)
    {
        Require(seconds is >= MinimumTimeoutSeconds and <= MaximumTimeoutSeconds, "Invalid timeout.");
        return seconds;
    }

    private static string? Optional(string? value, int length, string field) =>
        string.IsNullOrWhiteSpace(value) ? null : Text(value, length, field);

    private static string Text(string value, int length, string field)
    {
        Require(!string.IsNullOrWhiteSpace(value), $"{field} required.");
        var result = value.Trim();
        Require(result.Length <= length && !result.Any(char.IsControl), $"Invalid {field}.");
        return result;
    }
}
