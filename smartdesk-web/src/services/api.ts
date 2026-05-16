import type {
  AiDraftResponse,
  ChatAgentResponse,
  CreateTicketPayload,
  DashboardSummary,
  TicketDetail,
  TicketStatus,
  TicketSummary,
} from "../types/smartdesk";

const API_BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5000";

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      "Content-Type": "application/json",
      ...(options?.headers ?? {}),
    },
    ...options,
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Request failed with ${response.status}`);
  }

  return response.json() as Promise<T>;
}

export const smartdeskApi = {
  getDashboardSummary: () => request<DashboardSummary>("/dashboard/summary"),
  getTickets: (status = "All", search = "") =>
    request<TicketSummary[]>(`/tickets?status=${encodeURIComponent(status)}&search=${encodeURIComponent(search)}`),
  getTicket: (id: string) => request<TicketDetail>(`/tickets/${id}`),
  createTicket: (payload: CreateTicketPayload) =>
    request<TicketDetail>("/tickets", {
      method: "POST",
      body: JSON.stringify(payload),
    }),
  addMessage: (ticketId: string, content: string) =>
    request<TicketDetail>(`/tickets/${ticketId}/messages`, {
      method: "POST",
      body: JSON.stringify({
        authorName: "Support Agent",
        authorRole: "Agent",
        content,
      }),
    }),
  assignTicket: (ticketId: string, assignedTo: string, assignedTeam: string) =>
    request<TicketDetail>(`/tickets/${ticketId}/assign`, {
      method: "POST",
      body: JSON.stringify({ assignedTo, assignedTeam }),
    }),
  updateStatus: (ticketId: string, status: TicketStatus) =>
    request<TicketDetail>(`/tickets/${ticketId}/status`, {
      method: "PATCH",
      body: JSON.stringify({ status }),
    }),
  createDraftReply: (ticketId: string, query = "") =>
    request<AiDraftResponse>("/ai/draft-reply", {
      method: "POST",
      body: JSON.stringify({ ticketId, query }),
    }),
  chatAgent: (message: string, ticketId?: string | null, userName = "Ravi") =>
    request<ChatAgentResponse>("/chat/agent", {
      method: "POST",
      body: JSON.stringify({ message, ticketId, userName }),
    }),
};
