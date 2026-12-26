namespace SoumaPrinter;

public enum PrintState { New, Ready, Queued, Assigned, Printing, Completed, Error, Timeout, NeedsReview, Rejected, Canceled, ReprintPending, ReprintApproved, Transferred }
public enum BankState { Pending, CheckingConnection, Connected, Sending, Acknowledged, Rejected, ConnectionFailed, RetryPending, Timeout, NeedsReview, NotRequired }
