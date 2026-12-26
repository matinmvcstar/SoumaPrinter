namespace SoumaPrinter;

public partial class PrinterCommand : TenantRow
{
    private PrinterCommand() { }
    public CommandOutcome Outcome => (CommandOutcome)CommandStatus;
    public Guid CommandKey { get; private set; } = Guid.NewGuid();
    public Guid GroupKey { get; private set; }
    public Guid PrinterId { get; private set; }
    public Guid BootId { get; private set; }
    public string CommandType { get; private set; } = string.Empty;
    public byte CommandStatus { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTime ExpiresUtc { get; private set; }
    public DateTime? ReceivedUtc { get; private set; }
    public DateTime? ExecutedUtc { get; private set; }
    public string? ResultCode { get; private set; }
    public PrinterCommand(PrinterStatus status, Control command, Guid group, Guid actor, DateTime now)
        : base(status?.TenantId ?? throw new InvalidOperationException("Printer tenant required."))
    {
        Require(group != Guid.Empty && actor != Guid.Empty && Enum.IsDefined(command), "Invalid command");
        Require(now.Kind == DateTimeKind.Utc && now <= DateTime.MaxValue.AddSeconds(-30), "UTC required.");
        CreatedUtc = now;
        PrinterId = status.PrinterId;
        BootId = status.BootId;
        CreatedBy = actor;
        GroupKey = group;
        CommandType = command.ToString();
        ExpiresUtc = now.AddSeconds(30);
    }

    public static IReadOnlyList<PrinterCommand> CreateGroup(Guid tenant, IEnumerable<PrinterStatus> targets,
        Control command, Guid actor, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(targets);
        var group = Guid.NewGuid();
        var ids = new HashSet<Guid>();
        var commands = new List<PrinterCommand>();
        foreach (var target in targets)
        {
            ArgumentNullException.ThrowIfNull(target);
            Require(target.TenantId == tenant, "Invalid command tenant.");
            Require(ids.Add(target.PrinterId), "Duplicate printer in group.");
            commands.Add(new PrinterCommand(target, command, group, actor, now));
        }
        Require(commands.Count > 0, "Select at least one printer.");
        return commands.AsReadOnly();
    }

    // Use on prior pending rows in the transaction issuing a new command.
    public bool SupersedeBy(PrinterCommand newer)
    {
        ArgumentNullException.ThrowIfNull(newer);
        RequireTenant(newer);
        if (Outcome != CommandOutcome.Pending || newer.Outcome != CommandOutcome.Pending ||
            PrinterId != newer.PrinterId || BootId != newer.BootId || newer.CreatedUtc < CreatedUtc)
            return false;
        bool stop = newer.CommandType is "Stop" or "Pause" or "Lock";
        if (!(stop && CommandType is "Start" or "Resume") &&
            !(newer.CommandType == "Lock" && CommandType == "Unlock")) return false;
        Complete(CommandOutcome.Superseded, "SUPERSEDED");
        return true;
    }

    public bool Expire(DateTime now)
    {
        Require(now.Kind == DateTimeKind.Utc, "UTC required.");
        if (Outcome != CommandOutcome.Pending || now < ExpiresUtc) return false;
        Complete(CommandOutcome.Expired, "EXPIRED");
        return true;
    }

    public CommandOutcome ApplyTo(Printer printer, PrinterStatus state, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(printer);
        ArgumentNullException.ThrowIfNull(state);
        RequireTenant(printer, state);
        Require(printer.Id == PrinterId && state.PrinterId == PrinterId, "Wrong printer.");
        if (Outcome != CommandOutcome.Pending) return Outcome;
        Require(now.Kind == DateTimeKind.Utc && now >= CreatedUtc, "Invalid receipt time.");
        ReceivedUtc = now;
        if (Expire(now)) return Outcome;
        if (BootId != state.BootId) return Complete(CommandOutcome.Expired, "STALE_SESSION");
        if (!Enum.TryParse<Control>(CommandType, out var command) || !Enum.IsDefined(command) ||
            command.ToString() != CommandType) return Complete(CommandOutcome.Rejected, "UNKNOWN_COMMAND");
        try { state.Apply(printer, command, now); }
        catch (InvalidOperationException) { return Complete(CommandOutcome.Rejected, "STATE_REJECTED"); }
        ExecutedUtc = now;
        return Complete(CommandOutcome.Applied, "APPLIED");
    }

    public void Execute(Printer printer, PrinterStatus state, DateTime now)
    {
        var result = ApplyTo(printer, state, now);
        Require(result != CommandOutcome.Rejected, "Printer command rejected.");
    }

    private CommandOutcome Complete(CommandOutcome outcome, string code)
    {
        CommandStatus = (byte)outcome;
        ResultCode = code;
        return outcome;
    }
}

public enum CommandOutcome : byte { Pending = 0, Applied = 3, Rejected = 4, Expired = 5, Superseded = 6 }
