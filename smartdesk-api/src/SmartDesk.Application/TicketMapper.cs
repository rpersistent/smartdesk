using SmartDesk.Contracts;
using SmartDesk.Domain;

namespace SmartDesk.Application;

public sealed class TicketMapper(SlaCalculator slaCalculator)
{
    public TicketSummaryResponse ToSummary(Ticket ticket)
    {
        return new TicketSummaryResponse(
            ticket.Id,
            ticket.TicketNumber,
            ticket.Title,
            ticket.Priority.ToString(),
            ticket.Status.ToString(),
            ticket.Category,
            ticket.CreatedByName,
            ticket.AssignedTo,
            ticket.AssignedTeam,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.DueAt,
            slaCalculator.Calculate(ticket));
    }

    public TicketDetailResponse ToDetail(Ticket ticket)
    {
        return new TicketDetailResponse(
            ticket.Id,
            ticket.TicketNumber,
            ticket.Title,
            ticket.Description,
            ticket.Priority.ToString(),
            ticket.Status.ToString(),
            ticket.Category,
            ticket.CreatedBy,
            ticket.CreatedByName,
            ticket.AssignedTo,
            ticket.AssignedTeam,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.DueAt,
            slaCalculator.Calculate(ticket),
            ticket.Messages
                .OrderBy(message => message.CreatedAt)
                .Select(message => new MessageResponse(
                    message.Id,
                    message.AuthorName,
                    message.AuthorRole.ToString(),
                    message.Content,
                    message.CreatedAt))
                .ToList(),
            ticket.AIResponses
                .OrderByDescending(response => response.CreatedAt)
                .Select(response => new AIResponseDto(
                    response.Id,
                    response.Category,
                    response.DraftReply,
                    response.ConfidenceScore,
                    response.SuggestedTeam,
                    response.Source,
                    response.CreatedAt))
                .ToList(),
            ticket.AuditLogs
                .OrderByDescending(log => log.CreatedAt)
                .Select(log => new AuditLogResponse(
                    log.Id,
                    log.Actor,
                    log.Action,
                    log.CreatedAt))
                .ToList());
    }
}
