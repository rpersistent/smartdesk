export type TicketStatus = "Open" | "InProgress" | "WaitingOnCustomer" | "Resolved" | "Escalated";
export type TicketPriority = "P1" | "P2" | "P3" | "P4";
export type SlaState = "OnTrack" | "AtRisk" | "Breached" | "Completed";

export interface SlaResponse {
  state: SlaState;
  dueAt: string;
  remainingMinutes: number;
  progressPercent: number;
  isBreached: boolean;
}

export interface TicketSummary {
  id: string;
  ticketNumber: string;
  title: string;
  priority: TicketPriority;
  status: TicketStatus;
  category: string;
  createdByName: string;
  assignedTo?: string | null;
  assignedTeam?: string | null;
  createdAt: string;
  updatedAt: string;
  dueAt: string;
  sla: SlaResponse;
}

export interface TicketDetail extends TicketSummary {
  description: string;
  createdBy: string;
  messages: MessageResponse[];
  aiResponses: AiResponse[];
  auditLogs: AuditLogResponse[];
}

export interface MessageResponse {
  id: string;
  authorName: string;
  authorRole: "Customer" | "Agent" | "AI" | "System";
  content: string;
  createdAt: string;
}

export interface AiResponse {
  id: string;
  category: string;
  draftReply: string;
  confidenceScore: number;
  suggestedTeam: string;
  source: string;
  createdAt: string;
}

export interface AuditLogResponse {
  id: string;
  actor: string;
  action: string;
  createdAt: string;
}

export interface DashboardSummary {
  totalTickets: number;
  openTickets: number;
  inProgressTickets: number;
  resolvedTickets: number;
  breachedTickets: number;
  atRiskTickets: number;
  ticketsByPriority: Array<{ priority: TicketPriority; count: number }>;
  ticketsByCategory: Array<{ category: string; count: number }>;
}

export interface CreateTicketPayload {
  title: string;
  description: string;
  priority: TicketPriority;
  createdBy: string;
  createdByName: string;
}

export interface AiDraftResponse {
  category: string;
  draftReply: string;
  confidenceScore: number;
  suggestedTeam: string;
  sources: string[];
}

export interface ChatAgentResponse {
  reply: string;
  suggestedActions: string[];
  createdAt: string;
}
