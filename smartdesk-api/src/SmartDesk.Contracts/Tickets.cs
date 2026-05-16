namespace SmartDesk.Contracts;

public sealed record CreateTicketRequest(
    string Title,
    string Description,
    string Priority,
    string CreatedBy,
    string CreatedByName);

public sealed record AddMessageRequest(
    string AuthorName,
    string AuthorRole,
    string Content);

public sealed record AssignTicketRequest(
    string AssignedTo,
    string AssignedTeam);

public sealed record UpdateTicketStatusRequest(string Status);

public sealed record TicketSummaryResponse(
    Guid Id,
    string TicketNumber,
    string Title,
    string Priority,
    string Status,
    string Category,
    string CreatedByName,
    string? AssignedTo,
    string? AssignedTeam,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset DueAt,
    SlaResponse Sla);

public sealed record TicketDetailResponse(
    Guid Id,
    string TicketNumber,
    string Title,
    string Description,
    string Priority,
    string Status,
    string Category,
    string CreatedBy,
    string CreatedByName,
    string? AssignedTo,
    string? AssignedTeam,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset DueAt,
    SlaResponse Sla,
    IReadOnlyList<MessageResponse> Messages,
    IReadOnlyList<AIResponseDto> AIResponses,
    IReadOnlyList<AuditLogResponse> AuditLogs);

public sealed record MessageResponse(
    Guid Id,
    string AuthorName,
    string AuthorRole,
    string Content,
    DateTimeOffset CreatedAt);

public sealed record AIResponseDto(
    Guid Id,
    string Category,
    string DraftReply,
    double ConfidenceScore,
    string SuggestedTeam,
    string Source,
    DateTimeOffset CreatedAt);

public sealed record AuditLogResponse(
    Guid Id,
    string Actor,
    string Action,
    DateTimeOffset CreatedAt);

public sealed record SlaResponse(
    string State,
    DateTimeOffset DueAt,
    int RemainingMinutes,
    double ProgressPercent,
    bool IsBreached);

public sealed record DashboardSummaryResponse(
    int TotalTickets,
    int OpenTickets,
    int InProgressTickets,
    int ResolvedTickets,
    int BreachedTickets,
    int AtRiskTickets,
    IReadOnlyList<PriorityCountResponse> TicketsByPriority,
    IReadOnlyList<CategoryCountResponse> TicketsByCategory);

public sealed record PriorityCountResponse(string Priority, int Count);

public sealed record CategoryCountResponse(string Category, int Count);

public sealed record AiDraftRequest(Guid? TicketId, string Query);

public sealed record AiDraftResponse(
    string Category,
    string DraftReply,
    double ConfidenceScore,
    string SuggestedTeam,
    IReadOnlyList<string> Sources);

public sealed record ChatAgentRequest(
    string Message,
    Guid? TicketId,
    string UserName);

public sealed record ChatAgentResponse(
    string Reply,
    IReadOnlyList<string> SuggestedActions,
    DateTimeOffset CreatedAt);
