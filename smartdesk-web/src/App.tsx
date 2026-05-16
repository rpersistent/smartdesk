import { FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import {
  AlertTriangle,
  Bot,
  CheckCircle2,
  Clock3,
  Inbox,
  LayoutDashboard,
  Loader2,
  MessageSquare,
  PlusCircle,
  RefreshCw,
  Search,
  Send,
  Sparkles,
  Ticket,
  UserCheck,
  Wand2,
} from "lucide-react";
import type { LucideIcon } from "lucide-react";
import { smartdeskApi } from "./services/api";
import type {
  ChatAgentResponse,
  CreateTicketPayload,
  DashboardSummary,
  TicketDetail,
  TicketPriority,
  TicketStatus,
  TicketSummary,
} from "./types/smartdesk";

type PortalView = "dashboard" | "tickets" | "create" | "assistant";

type ChatMessage = {
  id: string;
  role: "user" | "assistant";
  content: string;
  actions?: string[];
};

const emptySummary: DashboardSummary = {
  totalTickets: 0,
  openTickets: 0,
  inProgressTickets: 0,
  resolvedTickets: 0,
  breachedTickets: 0,
  atRiskTickets: 0,
  ticketsByPriority: [],
  ticketsByCategory: [],
};

const statusOptions: Array<"All" | TicketStatus> = ["All", "Open", "InProgress", "WaitingOnCustomer", "Escalated", "Resolved"];
const priorityOptions: TicketPriority[] = ["P1", "P2", "P3", "P4"];

function App() {
  const [view, setView] = useState<PortalView>("dashboard");
  const [summary, setSummary] = useState<DashboardSummary>(emptySummary);
  const [tickets, setTickets] = useState<TicketSummary[]>([]);
  const [selectedTicketId, setSelectedTicketId] = useState<string | null>(null);
  const [selectedTicket, setSelectedTicket] = useState<TicketDetail | null>(null);
  const [statusFilter, setStatusFilter] = useState("All");
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [working, setWorking] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadTickets = useCallback(async () => {
    const [nextSummary, nextTickets] = await Promise.all([
      smartdeskApi.getDashboardSummary(),
      smartdeskApi.getTickets(statusFilter, search),
    ]);
    setSummary(nextSummary);
    setTickets(nextTickets);
    setSelectedTicketId((current) => current ?? nextTickets[0]?.id ?? null);
  }, [search, statusFilter]);

  const loadSelectedTicket = useCallback(async (ticketId: string | null) => {
    if (!ticketId) {
      setSelectedTicket(null);
      return;
    }

    const ticket = await smartdeskApi.getTicket(ticketId);
    setSelectedTicket(ticket);
  }, []);

  useEffect(() => {
    let ignore = false;

    async function load() {
      setLoading(true);
      setError(null);
      try {
        await loadTickets();
      } catch (err) {
        if (!ignore) {
          setError(err instanceof Error ? err.message : "Unable to load SmartDesk data.");
        }
      } finally {
        if (!ignore) {
          setLoading(false);
        }
      }
    }

    load();
    return () => {
      ignore = true;
    };
  }, [loadTickets]);

  useEffect(() => {
    let ignore = false;

    async function load() {
      setError(null);
      try {
        if (selectedTicketId) {
          const ticket = await smartdeskApi.getTicket(selectedTicketId);
          if (!ignore) {
            setSelectedTicket(ticket);
          }
        }
      } catch (err) {
        if (!ignore) {
          setError(err instanceof Error ? err.message : "Unable to load ticket.");
        }
      }
    }

    load();
    return () => {
      ignore = true;
    };
  }, [selectedTicketId]);

  const refreshAll = async () => {
    setWorking(true);
    setError(null);
    try {
      await loadTickets();
      await loadSelectedTicket(selectedTicketId);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Unable to refresh.");
    } finally {
      setWorking(false);
    }
  };

  const handleTicketCreated = async (ticket: TicketDetail) => {
    setSelectedTicketId(ticket.id);
    setSelectedTicket(ticket);
    setView("tickets");
    await loadTickets();
  };

  const selectedSummary = useMemo(
    () => tickets.find((ticket) => ticket.id === selectedTicketId) ?? null,
    [selectedTicketId, tickets],
  );

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand-block">
          <div className="brand-mark">SD</div>
          <div>
            <p className="eyebrow">Semicolon Hackathon</p>
            <h1>SmartDesk</h1>
          </div>
        </div>

        <nav className="nav-list" aria-label="SmartDesk navigation">
          <NavButton icon={LayoutDashboard} label="Dashboard" active={view === "dashboard"} onClick={() => setView("dashboard")} />
          <NavButton icon={Ticket} label="Tickets" active={view === "tickets"} onClick={() => setView("tickets")} />
          <NavButton icon={PlusCircle} label="Create Ticket" active={view === "create"} onClick={() => setView("create")} />
          <NavButton icon={Bot} label="AI Agent" active={view === "assistant"} onClick={() => setView("assistant")} />
        </nav>

        <div className="sidebar-footer">
          <p className="muted-label">API</p>
          <strong>localhost:5000</strong>
          <span>AI service: localhost:8000</span>
        </div>
      </aside>

      <main className="main-area">
        <header className="topbar">
          <div>
            <p className="eyebrow">Support Operations Portal</p>
            <h2>{getPageTitle(view)}</h2>
          </div>
          <div className="topbar-actions">
            <button className="icon-button" type="button" onClick={refreshAll} aria-label="Refresh SmartDesk data" title="Refresh data">
              <RefreshCw size={18} className={working ? "spin" : ""} />
            </button>
            <button className="primary-button" type="button" onClick={() => setView("create")}>
              <PlusCircle size={18} />
              New Ticket
            </button>
          </div>
        </header>

        {error ? <div className="error-banner">{error}</div> : null}

        <div className="portal-grid">
          <section className="workspace">
            {loading ? (
              <LoadingState />
            ) : view === "dashboard" ? (
              <Dashboard summary={summary} tickets={tickets} onSelectTicket={(id) => {
                setSelectedTicketId(id);
                setView("tickets");
              }} />
            ) : view === "tickets" ? (
              <TicketsWorkspace
                tickets={tickets}
                selectedTicket={selectedTicket}
                selectedSummary={selectedSummary}
                selectedTicketId={selectedTicketId}
                statusFilter={statusFilter}
                search={search}
                working={working}
                onStatusFilterChange={setStatusFilter}
                onSearchChange={setSearch}
                onSelectTicket={setSelectedTicketId}
                onTicketChanged={async (ticket) => {
                  setSelectedTicket(ticket);
                  await loadTickets();
                }}
                onWorkingChange={setWorking}
                onError={setError}
              />
            ) : view === "create" ? (
              <CreateTicketPanel onCreated={handleTicketCreated} onError={setError} />
            ) : (
              <AssistantWorkspace selectedTicket={selectedTicket} />
            )}
          </section>

          <ChatAgentDock selectedTicket={selectedTicket} onOpenAssistant={() => setView("assistant")} />
        </div>
      </main>
    </div>
  );
}

function NavButton({ icon: Icon, label, active, onClick }: { icon: LucideIcon; label: string; active: boolean; onClick: () => void }) {
  return (
    <button className={`nav-button ${active ? "active" : ""}`} type="button" onClick={onClick}>
      <Icon size={19} />
      <span>{label}</span>
    </button>
  );
}

function Dashboard({
  summary,
  tickets,
  onSelectTicket,
}: {
  summary: DashboardSummary;
  tickets: TicketSummary[];
  onSelectTicket: (ticketId: string) => void;
}) {
  const urgentTickets = tickets
    .filter((ticket) => ticket.priority === "P1" || ticket.sla.state === "AtRisk" || ticket.sla.state === "Breached")
    .slice(0, 4);

  return (
    <div className="page-stack">
      <div className="stat-grid">
        <StatCard icon={Inbox} label="Total Tickets" value={summary.totalTickets} accent="blue" />
        <StatCard icon={Clock3} label="In Progress" value={summary.inProgressTickets} accent="teal" />
        <StatCard icon={AlertTriangle} label="At Risk" value={summary.atRiskTickets} accent="amber" />
        <StatCard icon={CheckCircle2} label="Resolved" value={summary.resolvedTickets} accent="green" />
      </div>

      <div className="dashboard-grid">
        <section className="panel">
          <PanelHeader icon={AlertTriangle} title="Priority Queue" />
          <div className="ticket-list compact">
            {urgentTickets.map((ticket) => (
              <button className="ticket-row" key={ticket.id} type="button" onClick={() => onSelectTicket(ticket.id)}>
                <div>
                  <strong>{ticket.ticketNumber}</strong>
                  <span>{ticket.title}</span>
                </div>
                <div className="row-meta">
                  <PriorityPill priority={ticket.priority} />
                  <SlaBadge state={ticket.sla.state} />
                </div>
              </button>
            ))}
          </div>
        </section>

        <section className="panel">
          <PanelHeader icon={LayoutDashboard} title="Category Load" />
          <div className="bar-list">
            {summary.ticketsByCategory.map((item) => (
              <div className="bar-row" key={item.category}>
                <div className="bar-label">
                  <span>{item.category}</span>
                  <strong>{item.count}</strong>
                </div>
                <div className="bar-track">
                  <div style={{ width: `${Math.max(12, (item.count / Math.max(1, summary.totalTickets)) * 100)}%` }} />
                </div>
              </div>
            ))}
          </div>
        </section>
      </div>

      <section className="panel">
        <PanelHeader icon={Ticket} title="Recent Tickets" />
        <div className="table-list">
          {tickets.slice(0, 6).map((ticket) => (
            <button className="table-row" key={ticket.id} type="button" onClick={() => onSelectTicket(ticket.id)}>
              <span>{ticket.ticketNumber}</span>
              <strong>{ticket.title}</strong>
              <StatusPill status={ticket.status} />
              <SlaBadge state={ticket.sla.state} />
            </button>
          ))}
        </div>
      </section>
    </div>
  );
}

function TicketsWorkspace({
  tickets,
  selectedTicket,
  selectedSummary,
  selectedTicketId,
  statusFilter,
  search,
  working,
  onStatusFilterChange,
  onSearchChange,
  onSelectTicket,
  onTicketChanged,
  onWorkingChange,
  onError,
}: {
  tickets: TicketSummary[];
  selectedTicket: TicketDetail | null;
  selectedSummary: TicketSummary | null;
  selectedTicketId: string | null;
  statusFilter: string;
  search: string;
  working: boolean;
  onStatusFilterChange: (value: string) => void;
  onSearchChange: (value: string) => void;
  onSelectTicket: (id: string) => void;
  onTicketChanged: (ticket: TicketDetail) => Promise<void>;
  onWorkingChange: (working: boolean) => void;
  onError: (message: string | null) => void;
}) {
  return (
    <div className="ticket-workspace">
      <section className="panel queue-panel">
        <div className="queue-tools">
          <label className="search-box">
            <Search size={17} />
            <input value={search} onChange={(event) => onSearchChange(event.target.value)} placeholder="Search tickets" />
          </label>
          <select value={statusFilter} onChange={(event) => onStatusFilterChange(event.target.value)}>
            {statusOptions.map((status) => (
              <option key={status} value={status}>
                {formatStatus(status)}
              </option>
            ))}
          </select>
        </div>
        <div className="ticket-list">
          {tickets.map((ticket) => (
            <button
              className={`ticket-row ${ticket.id === selectedTicketId ? "selected" : ""}`}
              key={ticket.id}
              type="button"
              onClick={() => onSelectTicket(ticket.id)}
            >
              <div>
                <strong>{ticket.ticketNumber}</strong>
                <span>{ticket.title}</span>
                <small>{ticket.category} · {ticket.createdByName}</small>
              </div>
              <div className="row-meta">
                <PriorityPill priority={ticket.priority} />
                <SlaBadge state={ticket.sla.state} />
              </div>
            </button>
          ))}
        </div>
      </section>

      <TicketDetailPanel
        ticket={selectedTicket}
        fallback={selectedSummary}
        working={working}
        onTicketChanged={onTicketChanged}
        onWorkingChange={onWorkingChange}
        onError={onError}
      />
    </div>
  );
}

function TicketDetailPanel({
  ticket,
  fallback,
  working,
  onTicketChanged,
  onWorkingChange,
  onError,
}: {
  ticket: TicketDetail | null;
  fallback: TicketSummary | null;
  working: boolean;
  onTicketChanged: (ticket: TicketDetail) => Promise<void>;
  onWorkingChange: (working: boolean) => void;
  onError: (message: string | null) => void;
}) {
  const [message, setMessage] = useState("");
  const visibleTicket = ticket ?? fallback;

  const runAction = async (action: () => Promise<TicketDetail>) => {
    if (!visibleTicket) {
      return;
    }

    onWorkingChange(true);
    onError(null);
    try {
      const updated = await action();
      await onTicketChanged(updated);
    } catch (err) {
      onError(err instanceof Error ? err.message : "Ticket action failed.");
    } finally {
      onWorkingChange(false);
    }
  };

  if (!visibleTicket) {
    return (
      <section className="panel detail-panel empty-state">
        <Inbox size={42} />
        <h3>No ticket selected</h3>
      </section>
    );
  }

  return (
    <section className="panel detail-panel">
      <div className="detail-header">
        <div>
          <div className="detail-kicker">
            <span>{visibleTicket.ticketNumber}</span>
            <PriorityPill priority={visibleTicket.priority} />
            <SlaBadge state={visibleTicket.sla.state} />
          </div>
          <h3>{visibleTicket.title}</h3>
          <p>{ticket?.description ?? "Loading ticket details..."}</p>
        </div>
        <StatusPill status={visibleTicket.status} />
      </div>

      <div className="meta-grid">
        <MetaItem label="Requester" value={visibleTicket.createdByName} />
        <MetaItem label="Team" value={visibleTicket.assignedTeam ?? "Unassigned"} />
        <MetaItem label="Owner" value={visibleTicket.assignedTo ?? "Unassigned"} />
        <MetaItem label="Due" value={formatDateTime(visibleTicket.dueAt)} />
      </div>

      <div className="action-strip">
        <button className="secondary-button" type="button" disabled={working} onClick={() => runAction(() => smartdeskApi.assignTicket(visibleTicket.id, "Ravi Gupta", visibleTicket.assignedTeam ?? "Support Desk"))}>
          <UserCheck size={17} />
          Assign to Ravi
        </button>
        <button className="secondary-button" type="button" disabled={working} onClick={() => runAction(() => smartdeskApi.updateStatus(visibleTicket.id, "InProgress"))}>
          <Clock3 size={17} />
          Start Work
        </button>
        <button className="secondary-button" type="button" disabled={working} onClick={() => runAction(() => smartdeskApi.updateStatus(visibleTicket.id, "Resolved"))}>
          <CheckCircle2 size={17} />
          Resolve
        </button>
      </div>

      {ticket ? (
        <>
          <section className="ai-panel">
            <div>
              <PanelHeader icon={Sparkles} title="AI Suggestion" />
              <p>{ticket.aiResponses[0]?.draftReply ?? "No AI suggestion yet."}</p>
              <div className="confidence-row">
                <span>Confidence</span>
                <strong>{Math.round((ticket.aiResponses[0]?.confidenceScore ?? 0) * 100)}%</strong>
              </div>
            </div>
            <button
              className="primary-button"
              type="button"
              disabled={working}
              onClick={async () => {
                onWorkingChange(true);
                onError(null);
                try {
                  await smartdeskApi.createDraftReply(ticket.id);
                  const updated = await smartdeskApi.getTicket(ticket.id);
                  await onTicketChanged(updated);
                } catch (err) {
                  onError(err instanceof Error ? err.message : "AI draft failed.");
                } finally {
                  onWorkingChange(false);
                }
              }}
            >
              <Wand2 size={17} />
              AI Suggest
            </button>
          </section>

          <form
            className="message-form"
            onSubmit={(event) => {
              event.preventDefault();
              const content = message.trim();
              if (!content) {
                return;
              }
              setMessage("");
              runAction(() => smartdeskApi.addMessage(ticket.id, content));
            }}
          >
            <input value={message} onChange={(event) => setMessage(event.target.value)} placeholder="Add agent note or customer reply" />
            <button className="icon-button dark" type="submit" aria-label="Send message">
              <Send size={17} />
            </button>
          </form>

          <div className="timeline">
            {ticket.messages.map((item) => (
              <article className="timeline-item" key={item.id}>
                <div>
                  <strong>{item.authorName}</strong>
                  <span>{item.authorRole} · {formatDateTime(item.createdAt)}</span>
                </div>
                <p>{item.content}</p>
              </article>
            ))}
          </div>
        </>
      ) : null}
    </section>
  );
}

function CreateTicketPanel({
  onCreated,
  onError,
}: {
  onCreated: (ticket: TicketDetail) => Promise<void>;
  onError: (message: string | null) => void;
}) {
  const [form, setForm] = useState<CreateTicketPayload>({
    title: "",
    description: "",
    priority: "P2",
    createdBy: "ravi",
    createdByName: "Ravi Gupta",
  });
  const [submitting, setSubmitting] = useState(false);

  async function submit(event: FormEvent) {
    event.preventDefault();
    setSubmitting(true);
    onError(null);
    try {
      const ticket = await smartdeskApi.createTicket(form);
      setForm((current) => ({ ...current, title: "", description: "" }));
      await onCreated(ticket);
    } catch (err) {
      onError(err instanceof Error ? err.message : "Unable to create ticket.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <section className="panel create-panel">
      <PanelHeader icon={PlusCircle} title="Create Ticket" />
      <form className="create-form" onSubmit={submit}>
        <label>
          <span>Title</span>
          <input value={form.title} onChange={(event) => setForm({ ...form, title: event.target.value })} placeholder="Login failing after password reset" required />
        </label>
        <label>
          <span>Description</span>
          <textarea value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} placeholder="Describe the issue, impact, and what the user already tried" required />
        </label>
        <div className="form-grid">
          <label>
            <span>Priority</span>
            <select value={form.priority} onChange={(event) => setForm({ ...form, priority: event.target.value as TicketPriority })}>
              {priorityOptions.map((priority) => (
                <option key={priority} value={priority}>
                  {priority}
                </option>
              ))}
            </select>
          </label>
          <label>
            <span>Requester Name</span>
            <input value={form.createdByName} onChange={(event) => setForm({ ...form, createdByName: event.target.value })} required />
          </label>
        </div>
        <button className="primary-button wide" type="submit" disabled={submitting}>
          {submitting ? <Loader2 size={18} className="spin" /> : <PlusCircle size={18} />}
          Create and Classify
        </button>
      </form>
    </section>
  );
}

function ChatAgentDock({ selectedTicket, onOpenAssistant }: { selectedTicket: TicketDetail | null; onOpenAssistant: () => void }) {
  const [messages, setMessages] = useState<ChatMessage[]>([
    {
      id: crypto.randomUUID(),
      role: "assistant",
      content: "Hi Ravi, I can help with ticket replies, SLA checks, routing, and escalation notes.",
      actions: ["Create ticket", "Check SLA", "Draft reply"],
    },
  ]);
  const [input, setInput] = useState("");
  const [sending, setSending] = useState(false);

  async function sendMessage(event: FormEvent) {
    event.preventDefault();
    const content = input.trim();
    if (!content) {
      return;
    }

    setInput("");
    const userMessage: ChatMessage = { id: crypto.randomUUID(), role: "user", content };
    setMessages((current) => [...current, userMessage]);
    setSending(true);

    try {
      const response: ChatAgentResponse = await smartdeskApi.chatAgent(content, selectedTicket?.id, "Ravi");
      setMessages((current) => [
        ...current,
        {
          id: crypto.randomUUID(),
          role: "assistant",
          content: response.reply,
          actions: response.suggestedActions,
        },
      ]);
    } catch (err) {
      setMessages((current) => [
        ...current,
        {
          id: crypto.randomUUID(),
          role: "assistant",
          content: err instanceof Error ? err.message : "I could not reach the chat service.",
        },
      ]);
    } finally {
      setSending(false);
    }
  }

  return (
    <aside className="chat-dock">
      <button className="dock-title" type="button" onClick={onOpenAssistant}>
        <Bot size={19} />
        <span>AI Chat Agent</span>
      </button>
      <div className="chat-context">
        {selectedTicket ? `${selectedTicket.ticketNumber} · ${selectedTicket.category}` : "General portal support"}
      </div>
      <div className="chat-feed">
        {messages.map((message) => (
          <article className={`chat-message ${message.role}`} key={message.id}>
            <p>{message.content}</p>
            {message.actions?.length ? (
              <div className="quick-actions">
                {message.actions.map((action) => (
                  <span key={action}>{action}</span>
                ))}
              </div>
            ) : null}
          </article>
        ))}
      </div>
      <form className="chat-form" onSubmit={sendMessage}>
        <input value={input} onChange={(event) => setInput(event.target.value)} placeholder="Ask the agent" />
        <button className="icon-button dark" type="submit" aria-label="Send chat message" disabled={sending}>
          {sending ? <Loader2 size={17} className="spin" /> : <Send size={17} />}
        </button>
      </form>
    </aside>
  );
}

function AssistantWorkspace({ selectedTicket }: { selectedTicket: TicketDetail | null }) {
  return (
    <section className="panel assistant-page">
      <PanelHeader icon={Bot} title="AI Agent" />
      <div className="assistant-grid">
        <div>
          <h3>{selectedTicket ? `${selectedTicket.ticketNumber}: ${selectedTicket.title}` : "Portal Assistant"}</h3>
          <p>
            {selectedTicket
              ? `Current category is ${selectedTicket.category}, status is ${formatStatus(selectedTicket.status)}, and the assigned team is ${selectedTicket.assignedTeam ?? "not assigned"}.`
              : "Select a ticket to make responses specific to the customer issue and SLA."}
          </p>
        </div>
        <div className="assistant-prompts">
          <span>Draft a customer reply</span>
          <span>Check SLA risk</span>
          <span>Suggest escalation note</span>
          <span>Summarize ticket timeline</span>
        </div>
      </div>
    </section>
  );
}

function StatCard({ icon: Icon, label, value, accent }: { icon: LucideIcon; label: string; value: number; accent: string }) {
  return (
    <article className={`stat-card ${accent}`}>
      <Icon size={22} />
      <span>{label}</span>
      <strong>{value}</strong>
    </article>
  );
}

function PanelHeader({ icon: Icon, title }: { icon: LucideIcon; title: string }) {
  return (
    <div className="panel-header">
      <Icon size={18} />
      <h3>{title}</h3>
    </div>
  );
}

function MetaItem({ label, value }: { label: string; value: string }) {
  return (
    <div className="meta-item">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}

function PriorityPill({ priority }: { priority: TicketPriority }) {
  return <span className={`pill priority ${priority.toLowerCase()}`}>{priority}</span>;
}

function StatusPill({ status }: { status: TicketStatus }) {
  return <span className={`pill status ${status.toLowerCase()}`}>{formatStatus(status)}</span>;
}

function SlaBadge({ state }: { state: string }) {
  return <span className={`pill sla ${state.toLowerCase()}`}>{formatStatus(state)}</span>;
}

function LoadingState() {
  return (
    <section className="panel loading-state">
      <Loader2 className="spin" size={28} />
      <span>Loading SmartDesk</span>
    </section>
  );
}

function getPageTitle(view: PortalView) {
  const titles: Record<PortalView, string> = {
    dashboard: "Dashboard",
    tickets: "Ticket Queue",
    create: "Create Ticket",
    assistant: "AI Agent",
  };

  return titles[view];
}

function formatStatus(value: string) {
  return value.replace(/([a-z])([A-Z])/g, "$1 $2");
}

function formatDateTime(value: string) {
  return new Intl.DateTimeFormat(undefined, {
    month: "short",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  }).format(new Date(value));
}

export default App;
