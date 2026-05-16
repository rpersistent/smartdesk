namespace SmartDesk.Domain;

public sealed class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; } = TicketPriority.P3;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public string Category { get; set; } = "General Support";
    public string CreatedBy { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? AssignedTeam { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset DueAt { get; set; } = DateTimeOffset.UtcNow.AddHours(24);
    public List<TicketMessage> Messages { get; set; } = [];
    public List<AIResponse> AIResponses { get; set; } = [];
    public List<AuditLog> AuditLogs { get; set; } = [];
}

public sealed class TicketMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public MessageAuthorRole AuthorRole { get; set; } = MessageAuthorRole.Customer;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AIResponse
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }
    public string Category { get; set; } = "General Support";
    public string DraftReply { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
    public string SuggestedTeam { get; set; } = "Support Desk";
    public string Source { get; set; } = "SmartDesk AI";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }
    public string Actor { get; set; } = "System";
    public string Action { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
