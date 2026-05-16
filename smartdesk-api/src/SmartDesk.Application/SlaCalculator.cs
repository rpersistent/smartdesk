using SmartDesk.Contracts;
using SmartDesk.Domain;

namespace SmartDesk.Application;

public sealed class SlaCalculator
{
    public DateTimeOffset GetDueAt(TicketPriority priority, DateTimeOffset createdAt)
    {
        var hours = priority switch
        {
            TicketPriority.P1 => 4,
            TicketPriority.P2 => 8,
            TicketPriority.P3 => 24,
            TicketPriority.P4 => 72,
            _ => 24
        };

        return createdAt.AddHours(hours);
    }

    public SlaResponse Calculate(Ticket ticket, DateTimeOffset? nowOverride = null)
    {
        var now = nowOverride ?? DateTimeOffset.UtcNow;
        var totalMinutes = Math.Max(1, (ticket.DueAt - ticket.CreatedAt).TotalMinutes);
        var remainingMinutes = (int)Math.Ceiling((ticket.DueAt - now).TotalMinutes);
        var elapsedMinutes = Math.Max(0, (now - ticket.CreatedAt).TotalMinutes);
        var progressPercent = Math.Clamp(elapsedMinutes / totalMinutes * 100, 0, 100);

        var state = ticket.Status == TicketStatus.Resolved
            ? SlaState.Completed
            : remainingMinutes <= 0
                ? SlaState.Breached
                : progressPercent >= 75 || remainingMinutes <= 120
                    ? SlaState.AtRisk
                    : SlaState.OnTrack;

        return new SlaResponse(
            state.ToString(),
            ticket.DueAt,
            Math.Max(0, remainingMinutes),
            Math.Round(progressPercent, 1),
            state == SlaState.Breached);
    }
}
