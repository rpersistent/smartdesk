using System.Text.Json;
using System.Text.Json.Serialization;
using SmartDesk.Application;
using SmartDesk.Domain;

namespace SmartDesk.Infrastructure;

public sealed class JsonTicketRepository : ITicketRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonTicketRepository(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "tickets.json");

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(CreateSeedTickets(), _jsonOptions));
        }
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadTicketsAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tickets = await GetAllAsync(cancellationToken);
        return tickets.FirstOrDefault(ticket => ticket.Id == id);
    }

    public async Task<Ticket> SaveAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var tickets = (await ReadTicketsAsync(cancellationToken)).ToList();
            var index = tickets.FindIndex(existing => existing.Id == ticket.Id);
            if (index >= 0)
            {
                tickets[index] = ticket;
            }
            else
            {
                tickets.Add(ticket);
            }

            await WriteTicketsAsync(tickets, cancellationToken);
            return ticket;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<IReadOnlyList<Ticket>> ReadTicketsAsync(CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(_filePath);
        var tickets = await JsonSerializer.DeserializeAsync<List<Ticket>>(stream, _jsonOptions, cancellationToken);
        return tickets ?? [];
    }

    private async Task WriteTicketsAsync(IReadOnlyList<Ticket> tickets, CancellationToken cancellationToken)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, tickets, _jsonOptions, cancellationToken);
    }

    private static IReadOnlyList<Ticket> CreateSeedTickets()
    {
        var now = DateTimeOffset.UtcNow;

        var t1 = CreateTicket(
            "SD-0001",
            "Login failing after password reset",
            "User can reset password successfully but still receives invalid credential message while signing in.",
            TicketPriority.P1,
            TicketStatus.InProgress,
            "Authentication",
            "ravi",
            "Ravi Gupta",
            "Ananya",
            "Identity Support",
            now.AddHours(-2),
            now.AddHours(2),
            "Ask the user to confirm whether SSO or password login is being used. Check account lockout, identity provider sync, and recent password reset events.");

        var t2 = CreateTicket(
            "SD-0002",
            "VPN disconnects during client demos",
            "VPN drops every ten minutes on office Wi-Fi and blocks access to internal demo tools.",
            TicketPriority.P2,
            TicketStatus.Open,
            "Network",
            "rishika",
            "Rishika Sharma",
            null,
            "Network Operations",
            now.AddHours(-5),
            now.AddHours(3),
            "Collect VPN client logs and current network SSID. Suggest switching to backup tunnel while Network Operations checks gateway health.");

        var t3 = CreateTicket(
            "SD-0003",
            "New employee needs CRM access",
            "Manager requested CRM access for a new sales executive joining today.",
            TicketPriority.P3,
            TicketStatus.Open,
            "Access Management",
            "meera",
            "Meera Nair",
            "Karan",
            "Access Desk",
            now.AddHours(-4),
            now.AddHours(20),
            "Verify manager approval and role template, then provision CRM access with least-privilege permissions.");

        var t4 = CreateTicket(
            "SD-0004",
            "Laptop screen flickering after update",
            "Screen flickers when connected to an external monitor after the latest driver update.",
            TicketPriority.P4,
            TicketStatus.WaitingOnCustomer,
            "Hardware",
            "arjun",
            "Arjun Menon",
            "Devika",
            "Device Support",
            now.AddDays(-1),
            now.AddDays(2),
            "Ask for laptop model, monitor model, cable type, and current display driver version. Recommend rollback if flicker began immediately after update.");

        var t5 = CreateTicket(
            "SD-0005",
            "Payroll portal timeout resolved",
            "Employee reported timeout while downloading payslip. Cache clear and portal retry resolved the issue.",
            TicketPriority.P3,
            TicketStatus.Resolved,
            "Business Application",
            "nisha",
            "Nisha Kapoor",
            "Imran",
            "Business Apps",
            now.AddDays(-2),
            now.AddDays(-1),
            "Confirm the user can download the payslip and close with self-service steps for browser cache and alternate browser retry.");

        return [t1, t2, t3, t4, t5];
    }

    private static Ticket CreateTicket(
        string number,
        string title,
        string description,
        TicketPriority priority,
        TicketStatus status,
        string category,
        string createdBy,
        string createdByName,
        string? assignedTo,
        string? assignedTeam,
        DateTimeOffset createdAt,
        DateTimeOffset dueAt,
        string draftReply)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TicketNumber = number,
            Title = title,
            Description = description,
            Priority = priority,
            Status = status,
            Category = category,
            CreatedBy = createdBy,
            CreatedByName = createdByName,
            AssignedTo = assignedTo,
            AssignedTeam = assignedTeam,
            CreatedAt = createdAt,
            UpdatedAt = createdAt.AddMinutes(25),
            DueAt = dueAt
        };

        ticket.Messages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            AuthorName = createdByName,
            AuthorRole = MessageAuthorRole.Customer,
            Content = description,
            CreatedAt = createdAt
        });

        ticket.AIResponses.Add(new AIResponse
        {
            TicketId = ticket.Id,
            Category = category,
            DraftReply = draftReply,
            ConfidenceScore = 0.86,
            SuggestedTeam = assignedTeam ?? "Support Desk",
            Source = "Seeded knowledge base",
            CreatedAt = createdAt.AddMinutes(1)
        });

        ticket.AuditLogs.Add(new AuditLog
        {
            TicketId = ticket.Id,
            Actor = "SmartDesk",
            Action = $"Seed ticket created and classified as {category}.",
            CreatedAt = createdAt
        });

        return ticket;
    }
}
