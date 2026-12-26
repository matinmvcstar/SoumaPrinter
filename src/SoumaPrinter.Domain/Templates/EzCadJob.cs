using System.Buffers;
using System.Security.Cryptography;
using System.Text.Json;

namespace SoumaPrinter;

public enum CardSide { Front, Back }

/// <summary>One immutable file revision. Key material is supplied by the caller and never persisted here.</summary>
public class EzCadJob : TenantRow
{
    private const byte Format = 1;
    private const int NonceLength = 12, TagLength = 16, HeaderLength = 1 + NonceLength + TagLength;
    private byte[] _ciphertext = [];
    private byte[] _fileHash = [];

    private EzCadJob() { } // EF Core

    public Guid ModelId { get; private set; }
    public string JobCode { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Side { get; private set; } = string.Empty;
    public int VersionNo { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public byte[] Ciphertext { get => _ciphertext.ToArray(); private set => _ciphertext = value; }
    public string KeyRef { get; private set; } = string.Empty;
    public byte[] FileHash { get => _fileHash.ToArray(); private set => _fileHash = value; }
    public Guid CreatedBy { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public bool Active { get; private set; }
    public bool IsDefault { get; private set; }
    public string? RequiresSdk { get; private set; }

    public static EzCadJob Create(CardModel model, string code, string title, CardSide side,
        string fileName, ReadOnlySpan<byte> content, Guid creator, string keyRef,
        ReadOnlySpan<byte> key, string? requiresSdk = null)
    {
        Require(Enum.IsDefined(side), "Unknown card side.");
        return new EzCadJob(model.TenantId!.Value, model.Id, code, title,
            side == CardSide.Front ? "F" : "B", 1, fileName, content, creator, keyRef, key, requiresSdk);
    }

    public EzCadJob NextVersion(string fileName, ReadOnlySpan<byte> content, Guid creator,
        string keyRef, ReadOnlySpan<byte> key, string? requiresSdk = null) =>
        new(TenantId!.Value, ModelId, JobCode, Title, Side, checked(VersionNo + 1),
            fileName, content, creator, keyRef, key, requiresSdk ?? RequiresSdk);

    private EzCadJob(Guid tenant, Guid model, string code, string title, string side, int version,
        string fileName, ReadOnlySpan<byte> content, Guid creator, string keyRef,
        ReadOnlySpan<byte> key, string? requiresSdk) : base(tenant)
    {
        Require(creator != Guid.Empty && model != Guid.Empty, "Creator and model required.");
        Require(content.Length > 0 && key.Length == 32, "Content and a 256-bit key required.");
        ModelId = model;
        CreatedBy = creator;
        JobCode = Text(code, 50);
        Rename(title);
        Side = side;
        VersionNo = version;
        FileName = Text(fileName, 240);
        Require(FileName.EndsWith(".ezd", StringComparison.OrdinalIgnoreCase) &&
            FileName.IndexOfAny(['/', '\\', ':', '*', '?', '"', '<', '>', '|']) < 0 &&
            FileName[..^4].Trim(' ', '.').Length > 0, "A plain .ezd file name is required.");
        RequiresSdk = requiresSdk == null ? null : Text(requiresSdk, 120);
        KeyRef = Text(keyRef, 200);
        _fileHash = SHA256.HashData(content);
        _ciphertext = new byte[checked(HeaderLength + content.Length)];
        _ciphertext[0] = Format;
        var nonce = _ciphertext.AsSpan(1, NonceLength);
        RandomNumberGenerator.Fill(nonce);
        using var aes = new AesGcm(key, TagLength);
        aes.Encrypt(nonce, content, _ciphertext.AsSpan(HeaderLength),
            _ciphertext.AsSpan(1 + NonceLength, TagLength), Context());
    }

    private static string Text(string value, int limit)
    {
        Require(!string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl) &&
            value.Trim().Length <= limit, "Invalid job metadata.");
        return value.Trim();
    }

    private byte[] Context() => JsonSerializer.SerializeToUtf8Bytes(new
    {
        Format, TenantId, ModelId, Id, JobCode, VersionNo, Side, FileName,
        KeyRef, CreatedBy, RequiresSdk, Hash = _fileHash
    });

    public void Rename(string title) => Title = Text(title, 150);

    public void Approve(Guid actor, ReadOnlySpan<byte> key)
    {
        Require(actor != Guid.Empty && ApprovedBy == null, "Invalid or repeated approval.");
        Verify(key, null);
        ApprovedBy = actor;
    }

    public void Activate()
    {
        Require(ApprovedBy.GetValueOrDefault() != Guid.Empty, "Approve the version first.");
        Active = true;
    }

    public void Deactivate() => Active = IsDefault = false;

    public void SetDefault(EzCadJob? previous = null)
    {
        Require(Active, "An inactive version cannot be the default.");
        if (previous != null)
        {
            RequireTenant(previous);
            Require(previous.ModelId == ModelId && previous.Side == Side && previous.IsDefault,
                "Default must belong to the same model and side.");
            previous.IsDefault = false;
        }
        IsDefault = true;
    }

    internal void EnsureEligible(CardModel model, string side)
    {
        RequireTenant(model);
        Require(ModelId == model.Id && model.Active && Side == side && Active &&
            ApprovedBy.GetValueOrDefault() != Guid.Empty && VersionNo > 0 &&
            _ciphertext.Length > HeaderLength && _ciphertext[0] == Format && _fileHash.Length == 32 &&
            FileName.EndsWith(".ezd", StringComparison.OrdinalIgnoreCase), "Job is not eligible.");
    }

    // Consume only the revision pinned to the current order, never a path or a new default.
    public void UseForOrder(PrintOrder order, PrintAttempt attempt, PrinterStatus device,
        CardModel model, string sdkVersion, DateTime nowUtc,
        ReadOnlySpan<byte> key, ReadOnlySpanAction<byte, Guid> consume)
    {
        ArgumentNullException.ThrowIfNull(consume);
        RequireTenant(order, attempt, device);
        Require(order.Status == PrintState.Printing && order.ModelId == ModelId &&
            attempt.OrderId == order.Id && attempt.PrinterId == order.PrinterId &&
            device.PrinterId == attempt.PrinterId && device.BootId == attempt.BootId &&
            device.LicenseValid && attempt.FinishedUtc == null &&
            nowUtc >= attempt.CreatedUtc && nowUtc < attempt.DeadlineUtc, "No active print order.");
        var side = order.FrontJobId == Id ? "F" : order.BackJobId == Id ? "B" : null;
        Require(side != null, "Version not assigned to this order.");
        EnsureEligible(model, side!);
        Require(RequiresSdk == null || string.Equals(RequiresSdk, sdkVersion, StringComparison.Ordinal),
            "Incompatible SDK version.");
        Verify(key, consume);
    }

    private void Verify(ReadOnlySpan<byte> key, ReadOnlySpanAction<byte, Guid>? consume)
    {
        Require(key.Length == 32 && _ciphertext.Length > HeaderLength && _ciphertext[0] == Format,
            "Unsupported job payload or key.");
        var plain = new byte[_ciphertext.Length - HeaderLength];
        try
        {
            using var aes = new AesGcm(key, TagLength);
            aes.Decrypt(_ciphertext.AsSpan(1, NonceLength), _ciphertext.AsSpan(HeaderLength),
                _ciphertext.AsSpan(1 + NonceLength, TagLength), plain, Context());
            if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(plain), _fileHash))
                throw new CryptographicException("Job integrity check failed.");
            consume?.Invoke(plain, Id);
        }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }
}
