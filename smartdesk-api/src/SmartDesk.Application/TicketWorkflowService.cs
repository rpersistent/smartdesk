using SmartDesk.Contracts;
using SmartDesk.Domain;

namespace SmartDesk.Application;

public sealed class TicketWorkflowService(
    ITicketRepository repository,
    IAiAssistantClient aiAssistantClient,
    SlaCalculator slaCalculator,
    TicketMapper mapper)
{
    public async Task<IReadOnlyList<TicketSummaryResponse>> GetTicketsAsync(
        string? status,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var tickets = await repository.GetAllAsync(cancellationToken);
        var query = tickets.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(ticket => ticket.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(ticket =>
                ticket.TicketNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                ticket.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                ticket.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                ticket.CreatedByName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                ticket.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderByDescending(ticket => ticket.UpdatedAt)
            .Select(mapper.ToSummary)
            .ToList();
    }

    public async Task<TicketDetailResponse?> GetTicketAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        return ticket is null ? null : mapper.ToDetail(ticket);
    }

    public async Task<TicketDetailResponse> CreateTicketAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var priority = ParseEnumOrDefault(request.Priority, TicketPriority.P3);
        var ai = await aiAssistantClient.DraftReplyAsync($"{request.Title}\n\n{request.Description}", null, cancellationToken);

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TicketNumber = await CreateTicketNumberAsync(cancellationToken),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = priority,
            Status = TicketStatus.Open,
            Category = ai.Category,
            CreatedBy = string.IsNullOrWhiteSpace(request.CreatedBy) ? "guest" : request.CreatedBy.Trim(),
            CreatedByName = string.IsNullOrWhiteSpace(request.CreatedByName) ? "Guest User" : request.CreatedByName.Trim(),
            AssignedTeam = ai.SuggestedTeam,
            CreatedAt = now,
            UpdatedAt = now,
            DueAt = slaCalculator.GetDueAt(priority, now)
        };

        ticket.Messages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            AuthorName = ticket.CreatedByName,
            AuthorRole = MessageAuthorRole.Customer,
            Content = request.Description.Trim(),
            CreatedAt = now
        });

        ticket.AIResponses.Add(new AIResponse
        {
            TicketId = ticket.Id,
            Category = ai.Category,
            DraftReply = ai.DraftReply,
            ConfidenceScore = ai.ConfidenceScore,
            SuggestedTeam = ai.SuggestedTeam,
            Source = string.Join(", ", ai.Sources),
            CreatedAt = now
        });

        ticket.AuditLogs.Add(new AuditLog
        {
            TicketId = ticket.Id,
            Actor = "SmartDesk",
            Action = $"Ticket created, classified as {ai.Category}, and routed to {ai.SuggestedTeam}.",
            CreatedAt = now
        });

        await repository.SaveAsync(ticket, cancellationToken);
        return mapper.ToDetail(ticket);
    }

    public async Task<TicketDetailResponse?> AddMessageAsync(Guid id, AddMessageRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;
        var role = ParseEnumOrDefault(request.AuthorRole, MessageAuthorRole.Agent);
        ticket.Messages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            AuthorName = string.IsNullOrWhiteSpace(request.AuthorName) ? "Support Agent" : request.AuthorName.Trim(),
            AuthorRole = role,
            Content = request.Content.Trim(),
            CreatedAt = now
        });
        ticket.UpdatedAt = now;
        ticket.AuditLogs.Add(new AuditLog
        {
            TicketId = ticket.Id,
            Actor = request.AuthorName,
            Action = "Message added to ticket timeline.",
            CreatedAt = now
        });

        await repository.SaveAsync(ticket, cancellationToken);
        return mapper.ToDetail(ticket);
    }

    public async Task<TicketDetailResponse?> AssignTicketAsync(Guid id, AssignTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;
        ticket.AssignedTo = request.AssignedTo.Trim();
        ticket.AssignedTeam = request.AssignedTeam.Trim();
        ticket.Status = ticket.Status == TicketStatus.Open ? TicketStatus.InProgress : ticket.Status;
        ticket.UpdatedAt = now;
        ticket.AuditLogs.Add(new AuditLog
        {
            TicketId = ticket.Id,
            Actor = "Support Lead",
            Action = $"Assigned to {ticket.AssignedTo} in {ticket.AssignedTeam}.",
            CreatedAt = now
        });

        await repository.SaveAsync(ticket, cancellationToken);
        return mapper.ToDetail(ticket);
    }

    public async Task<TicketDetailResponse?> UpdateStatusAsync(Guid id, UpdateTicketStatusRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        var status = ParseEnumOrDefault(request.Status, ticket.Status);
        var now = DateTimeOffset.UtcNow;
        ticket.Status = status;
        ticket.UpdatedAt = now;
        ticket.AuditLogs.Add(new AuditLog
        {
            TicketId = ticket.Id,
            Actor = "Support Agent",
            Action = $"Status changed to {status}.",
            CreatedAt = now
        });

        await repository.SaveAsync(ticket, cancellationToken);
        return mapper.ToDetail(ticket);
    }

    public async Task<AiDraftResponse?> CreateAiDraftAsync(AiDraftRequest request, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = null;
        var query = request.Query;

        if (request.TicketId is Guid ticketId)
        {
            ticket = await repository.GetByIdAsync(ticketId, cancellationToken);
            if (ticket is null)
            {
                return null;
            }

            query = string.IsNullOrWhiteSpace(query)
                ? $"{ticket.Title}\n\n{ticket.Description}"
                : query;
        }

        var ai = await aiAssistantClient.DraftReplyAsync(query, request.TicketId, cancellationToken);

        if (ticket is not null)
        {
            ticket.Category = ai.Category;
            ticket.AssignedTeam = ai.SuggestedTeam;
            ticket.AIResponses.Add(new AIResponse
            {
                TicketId = ticket.Id,
                Category = ai.Category,
                DraftReply = ai.DraftReply,
                ConfidenceScore = ai.ConfidenceScore,
                SuggestedTeam = ai.SuggestedTeam,
                Source = string.Join(", ", ai.Sources),
                CreatedAt = DateTimeOffset.UtcNow
            });
            ticket.UpdatedAt = DateTimeOffset.UtcNow;
            ticket.AuditLogs.Add(new AuditLog
            {
                TicketId = ticket.Id,
                Actor = "SmartDesk AI",
                Action = "Generated a new draft reply and routing suggestion.",
                CreatedAt = DateTimeOffset.UtcNow
            });
            await repository.SaveAsync(ticket, cancellationToken);
        }

        return ai;
    }

    public async Task<ChatAgentResponse?> ChatAsync(ChatAgentRequest request, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = null;
        if (request.TicketId is Guid ticketId)
        {
            ticket = await repository.GetByIdAsync(ticketId, cancellationToken);
            if (ticket is null)
            {
                return null;
            }
        }

        return await aiAssistantClient.ChatAsync(request.Message, ticket, request.UserName, cancellationToken);
    }

    public async Task<SlaResponse?> GetSlaAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        return ticket is null ? null : slaCalculator.Calculate(ticket);
    }

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await repository.GetAllAsync(cancellationToken);
        var sla = tickets.Select(ticket => slaCalculator.Calculate(ticket)).ToList();

        return new DashboardSummaryResponse(
            tickets.Count,
            tickets.Count(ticket => ticket.Status == TicketStatus.Open),
            tickets.Count(ticket => ticket.Status == TicketStatus.InProgress),
            tickets.Count(ticket => ticket.Status == TicketStatus.Resolved),
            sla.Count(item => item.State == SlaState.Breached.ToString()),
            sla.Count(item => item.State == SlaState.AtRisk.ToString()),
            tickets.GroupBy(ticket => ticket.Priority)
                .OrderBy(group => group.Key)
                .Select(group => new PriorityCountResponse(group.Key.ToString(), group.Count()))
                .ToList(),
            tickets.GroupBy(ticket => ticket.Category)
                .OrderByDescending(group => group.Count())
                .Select(group => new CategoryCountResponse(group.Key, group.Count()))
                .ToList());
    }

    private async Task<string> CreateTicketNumberAsync(CancellationToken cancellationToken)
    {
        var count = (await repository.GetAllAsync(cancellationToken)).Count + 1;
        return $"SD-{count:0000}";
    }

    private static TEnum ParseEnumOrDefault<TEnum>(string value, TEnum fallback)
        where TEnum : struct, Enum
    {
        return Enum.TryParse<TEnum>(value, ignoreCase: true, out var result) ? result : fallback;
    }
}
