using SmartDesk.Contracts;
using SmartDesk.Domain;

namespace SmartDesk.Application;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Ticket> SaveAsync(Ticket ticket, CancellationToken cancellationToken = default);
}

public interface IAiAssistantClient
{
    Task<AiDraftResponse> DraftReplyAsync(string query, Guid? ticketId, CancellationToken cancellationToken = default);
    Task<ChatAgentResponse> ChatAsync(string message, Ticket? ticket, string userName, CancellationToken cancellationToken = default);
}
