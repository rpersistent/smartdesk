namespace SmartDesk.Domain;

public enum TicketPriority
{
    P1,
    P2,
    P3,
    P4
}

public enum TicketStatus
{
    Open,
    InProgress,
    WaitingOnCustomer,
    Resolved,
    Escalated
}

public enum MessageAuthorRole
{
    Customer,
    Agent,
    AI,
    System
}

public enum SlaState
{
    OnTrack,
    AtRisk,
    Breached,
    Completed
}
