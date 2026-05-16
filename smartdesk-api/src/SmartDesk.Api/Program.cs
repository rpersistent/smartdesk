using System.Text.Json.Serialization;
using SmartDesk.Application;
using SmartDesk.Contracts;
using SmartDesk.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("SmartDeskFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000", "http://127.0.0.1:3000", "http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<SlaCalculator>();
builder.Services.AddSingleton<TicketMapper>();
builder.Services.AddSingleton<ITicketRepository>(_ =>
{
    var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
    return new JsonTicketRepository(dataDirectory);
});
builder.Services.AddHttpClient<IAiAssistantClient, AiServiceClient>(client =>
{
    var aiServiceUrl = builder.Configuration["SmartDesk:AiServiceUrl"] ?? "http://localhost:8000";
    client.BaseAddress = new Uri(aiServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(4);
});
builder.Services.AddScoped<TicketWorkflowService>();

var app = builder.Build();

app.UseCors("SmartDeskFrontend");

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "SmartDesk.Api",
    time = DateTimeOffset.UtcNow
}));

app.MapGet("/dashboard/summary", async (TicketWorkflowService workflow, CancellationToken cancellationToken) =>
{
    var summary = await workflow.GetDashboardSummaryAsync(cancellationToken);
    return Results.Ok(summary);
});

app.MapGet("/tickets", async (
    string? status,
    string? search,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    var tickets = await workflow.GetTicketsAsync(status, search, cancellationToken);
    return Results.Ok(tickets);
});

app.MapGet("/tickets/{id:guid}", async (
    Guid id,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    var ticket = await workflow.GetTicketAsync(id, cancellationToken);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPost("/tickets", async (
    CreateTicketRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.BadRequest(new { error = "Title and description are required." });
    }

    var ticket = await workflow.CreateTicketAsync(request, cancellationToken);
    return Results.Created($"/tickets/{ticket.Id}", ticket);
});

app.MapPost("/tickets/{id:guid}/messages", async (
    Guid id,
    AddMessageRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Content))
    {
        return Results.BadRequest(new { error = "Message content is required." });
    }

    var ticket = await workflow.AddMessageAsync(id, request, cancellationToken);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPost("/tickets/{id:guid}/assign", async (
    Guid id,
    AssignTicketRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.AssignedTo) || string.IsNullOrWhiteSpace(request.AssignedTeam))
    {
        return Results.BadRequest(new { error = "AssignedTo and AssignedTeam are required." });
    }

    var ticket = await workflow.AssignTicketAsync(id, request, cancellationToken);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPatch("/tickets/{id:guid}/status", async (
    Guid id,
    UpdateTicketStatusRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    var ticket = await workflow.UpdateStatusAsync(id, request, cancellationToken);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapGet("/tickets/{id:guid}/sla", async (
    Guid id,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    var sla = await workflow.GetSlaAsync(id, cancellationToken);
    return sla is null ? Results.NotFound() : Results.Ok(sla);
});

app.MapPost("/ai/draft-reply", async (
    AiDraftRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Query) && request.TicketId is null)
    {
        return Results.BadRequest(new { error = "Provide either query or ticketId." });
    }

    var draft = await workflow.CreateAiDraftAsync(request, cancellationToken);
    return draft is null ? Results.NotFound() : Results.Ok(draft);
});

app.MapPost("/chat/agent", async (
    ChatAgentRequest request,
    TicketWorkflowService workflow,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new { error = "Message is required." });
    }

    var chat = await workflow.ChatAsync(request, cancellationToken);
    return chat is null ? Results.NotFound() : Results.Ok(chat);
});

app.Run();
