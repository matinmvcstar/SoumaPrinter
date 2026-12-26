namespace SoumaPrinter;

public class PrinterClient : TenantRow
{
    private PrinterClient() { } // EF Core

    public Guid ClientGuid { get; private set; }

    public string MachineName { get; private set; }
        = string.Empty;

    public string ServicePrincipal { get; private set; }
        = string.Empty;

    public bool Active { get; private set; }

    public Guid? ApprovedBy { get; private set; }

    public static PrinterClient Create(
        Guid tenant,
        string machineName,
        string servicePrincipal)
    {
        return new PrinterClient(
            tenant,
            Guid.NewGuid(),
            machineName,
            servicePrincipal);
    }

    public static PrinterClient Register(
        Guid tenant,
        Guid clientGuid,
        string machineName,
        string servicePrincipal)
    {
        return new PrinterClient(
            tenant,
            clientGuid,
            machineName,
            servicePrincipal);
    }

    private PrinterClient(
        Guid tenant,
        Guid clientGuid,
        string machineName,
        string servicePrincipal)
        : base(tenant)
    {
        Require(
            clientGuid != Guid.Empty,
            "Client identifier is required.");

        ClientGuid = clientGuid;

        MachineName = ValidateMachineName(
            machineName);

        ServicePrincipal = ValidateServicePrincipal(
            servicePrincipal);

        Active = false;

        ApprovedBy = null;
    }

    public void Approve(Guid approvedBy)
    {
        Require(
            approvedBy != Guid.Empty,
            "Approver identifier is required.");

        Require(
            !IsApproved(),
            "Client is already approved.");

        ApprovedBy = approvedBy;

        Active = true;
    }

    public void RevokeApproval()
    {
        Require(
            IsApproved(),
            "Client is not approved.");

        ApprovedBy = null;

        Active = false;
    }

    public void Activate()
    {
        Require(
            IsApproved(),
            "Client approval is required.");

        Active = true;
    }

    public void Deactivate()
    {
        Active = false;
    }

    public void ChangeMachineName(string machineName)
    {
        var validatedName =
            ValidateMachineName(machineName);

        if (string.Equals(
            MachineName,
            validatedName,
            StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        MachineName = validatedName;

        InvalidateApproval();
    }

    public void ChangeServicePrincipal(
        string servicePrincipal)
    {
        var validatedPrincipal =
            ValidateServicePrincipal(servicePrincipal);

        if (string.Equals(
            ServicePrincipal,
            validatedPrincipal,
            StringComparison.Ordinal))
        {
            return;
        }

        ServicePrincipal = validatedPrincipal;

        InvalidateApproval();
    }

    public void UpdateIdentity(
        string machineName,
        string servicePrincipal)
    {
        var validatedMachineName =
            ValidateMachineName(machineName);

        var validatedPrincipal =
            ValidateServicePrincipal(servicePrincipal);

        var machineChanged = !string.Equals(
            MachineName,
            validatedMachineName,
            StringComparison.OrdinalIgnoreCase);

        var principalChanged = !string.Equals(
            ServicePrincipal,
            validatedPrincipal,
            StringComparison.Ordinal);

        if (!machineChanged && !principalChanged)
            return;

        MachineName = validatedMachineName;

        ServicePrincipal = validatedPrincipal;

        InvalidateApproval();
    }

    public bool IsApproved()
    {
        return ApprovedBy.HasValue &&
               ApprovedBy.Value != Guid.Empty;
    }

    public bool IsOperational()
    {
        return Active && IsApproved();
    }

    public void EnsureOperational()
    {
        Require(
            IsApproved(),
            "Client is not approved.");

        Require(
            Active,
            "Client is inactive.");
    }

    public bool MatchesIdentity(
        Guid clientGuid,
        string machineName,
        string servicePrincipal)
    {
        if (clientGuid == Guid.Empty)
            return false;

        if (string.IsNullOrWhiteSpace(machineName))
            return false;

        if (string.IsNullOrWhiteSpace(servicePrincipal))
            return false;

        return ClientGuid == clientGuid
            && string.Equals(
                MachineName,
                machineName.Trim(),
                StringComparison.OrdinalIgnoreCase)
            && string.Equals(
                ServicePrincipal,
                servicePrincipal.Trim(),
                StringComparison.Ordinal);
    }

    public void EnsureIdentity(
        Guid clientGuid,
        string machineName,
        string servicePrincipal)
    {
        Require(
            MatchesIdentity(
                clientGuid,
                machineName,
                servicePrincipal),
            "Client identity mismatch.");
    }

    private void InvalidateApproval()
    {
        ApprovedBy = null;

        Active = false;
    }

    private static string ValidateMachineName(
        string value)
    {
        Require(
            !string.IsNullOrWhiteSpace(value),
            "Machine name is required.");

        var trimmed = value.Trim();

        Require(
            trimmed.Length <= 150,
            "Machine name exceeds maximum length.");

        Require(
            !trimmed.Any(char.IsControl),
            "Machine name contains invalid characters.");

        return trimmed;
    }

    private static string ValidateServicePrincipal(
        string value)
    {
        Require(
            !string.IsNullOrWhiteSpace(value),
            "Service principal is required.");

        var trimmed = value.Trim();

        Require(
            trimmed.Length <= 450,
            "Service principal exceeds maximum length.");

        Require(
            !trimmed.Any(char.IsControl),
            "Service principal contains invalid characters.");

        return trimmed;
    }
}