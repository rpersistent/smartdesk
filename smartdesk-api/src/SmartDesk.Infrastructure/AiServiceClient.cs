using System.Net.Http.Json;
using SmartDesk.Application;
using SmartDesk.Contracts;
using SmartDesk.Domain;

namespace SmartDesk.Infrastructure;

public sealed class AiServiceClient(HttpClient httpClient) : IAiAssistantClient
{
    public async Task<AiDraftResponse> DraftReplyAsync(string query, Guid? ticketId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("/ai/draft-reply", new AiDraftRequest(ticketId, query), cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var ai = await response.Content.ReadFromJsonAsync<AiDraftResponse>(cancellationToken);
                if (ai is not null)
                {
                    return ai;
                }
            }
        }
        catch
        {
            // The product should still demo cleanly when the Python service is not running.
        }

        return CreateLocalDraft(query);
    }

    public async Task<ChatAgentResponse> ChatAsync(string message, Ticket? ticket, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("/chat/agent", new
            {
                message,
                ticketId = ticket?.Id,
                userName,
                ticketContext = ticket is null
                    ? null
                    : new
                    {
                        ticket.TicketNumber,
                        ticket.Title,
                        ticket.Description,
                        status = ticket.Status.ToString(),
                        priority = ticket.Priority.ToString(),
                        ticket.Category,
                        ticket.AssignedTeam,
                        ticket.DueAt
                    }
            }, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var chat = await response.Content.ReadFromJsonAsync<ChatAgentResponse>(cancellationToken);
                if (chat is not null)
                {
                    return chat;
                }
            }
        }
        catch
        {
            // Fallback keeps the chat agent useful without the Python service.
        }

        return CreateLocalChat(message, ticket, userName);
    }

    private static AiDraftResponse CreateLocalDraft(string query)
    {
        var lower = query.ToLowerInvariant();
        var (category, team, confidence, action) =
            lower.Contains("login") || lower.Contains("password") || lower.Contains("sso")
                ? ("Authentication", "Identity Support", 0.89, "check account lockout, password reset status, and identity provider sync")
                : lower.Contains("vpn") || lower.Contains("network") || lower.Contains("wifi") || lower.Contains("wi-fi")
                    ? ("Network", "Network Operations", 0.86, "collect VPN logs, network name, client version, and recent disconnect time")
                    : lower.Contains("access") || lower.Contains("permission") || lower.Contains("role")
                        ? ("Access Management", "Access Desk", 0.84, "verify manager approval and provision access using the right role template")
                        : lower.Contains("laptop") || lower.Contains("screen") || lower.Contains("monitor") || lower.Contains("hardware")
                            ? ("Hardware", "Device Support", 0.82, "capture device model, driver version, cable type, and recent hardware changes")
                            : ("General Support", "Support Desk", 0.74, "confirm impact, reproduction steps, urgency, and any recent changes");

        var reply = $"Hi, thanks for raising this. I have reviewed the issue and classified it as {category}. " +
            $"To move this forward, please {action}. We are routing this to {team} and will keep the SLA visible on this ticket.";

        return new AiDraftResponse(category, reply, confidence, team, ["SmartDesk local fallback"]);
    }

    private static ChatAgentResponse CreateLocalChat(string message, Ticket? ticket, string userName)
    {
        var actions = new List<string> { "Review latest ticket message", "Generate AI draft reply", "Check SLA status" };

        var reply = ticket is null
            ? $"Hi {userName}, I can help create a ticket, explain SLA status, or draft a response. Tell me the issue and priority."
            : $"For {ticket.TicketNumber}, the current status is {ticket.Status} and the category is {ticket.Category}. " +
              $"A good next step is to update the requester with what the {ticket.AssignedTeam ?? "Support Desk"} team is checking, then keep the SLA due time in view.";

        if (message.Contains("escalate", StringComparison.OrdinalIgnoreCase))
        {
            actions = ["Assign owner", "Notify team lead", "Add escalation note"];
            reply = ticket is null
                ? "I can help escalate once a ticket is selected. Open a ticket and I will suggest the owner, team, and escalation note."
                : $"{ticket.TicketNumber} can be escalated by assigning a named owner, adding an escalation note, and notifying {ticket.AssignedTeam ?? "Support Desk"}.";
        }

        return new ChatAgentResponse(reply, actions, DateTimeOffset.UtcNow);
    }
}
