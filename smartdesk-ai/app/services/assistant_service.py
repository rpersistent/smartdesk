from __future__ import annotations

from dataclasses import dataclass
from typing import Optional

from app.models.contracts import AiDraftResponse, ChatAgentResponse


@dataclass(frozen=True)
class Classification:
    category: str
    team: str
    confidence: float
    action: str
    sources: list[str]


class AssistantService:
    def draft_reply(self, query: str) -> AiDraftResponse:
        classification = self._classify(query)
        reply = (
            f"Hi, thanks for sharing the details. I have classified this as "
            f"{classification.category} and recommend routing it to {classification.team}. "
            f"Please {classification.action}. We will keep the SLA status visible on the ticket "
            f"and update you as soon as the next action is completed."
        )

        return AiDraftResponse(
            category=classification.category,
            draftReply=reply,
            confidenceScore=classification.confidence,
            suggestedTeam=classification.team,
            sources=classification.sources,
        )

    def chat(self, message: str, user_name: str, ticket_context: Optional[dict]) -> ChatAgentResponse:
        normalized = message.lower()

        if ticket_context:
            ticket_number = ticket_context.get("ticketNumber") or ticket_context.get("ticket_number") or "this ticket"
            status = ticket_context.get("status", "Open")
            priority = ticket_context.get("priority", "P3")
            category = ticket_context.get("category", "General Support")
            assigned_team = ticket_context.get("assignedTeam") or ticket_context.get("assigned_team") or "Support Desk"

            if "escalate" in normalized:
                return ChatAgentResponse(
                    reply=(
                        f"{ticket_number} is a {priority} {category} ticket. Escalate it by assigning a named owner, "
                        f"adding a short customer-impact note, and notifying {assigned_team}."
                    ),
                    suggestedActions=["Assign owner", "Add escalation note", "Notify support lead"],
                )

            if "sla" in normalized or "due" in normalized:
                return ChatAgentResponse(
                    reply=(
                        f"{ticket_number} is currently {status}. Keep the SLA badge visible, prioritize the next "
                        f"customer update, and move ownership to {assigned_team} if no owner is assigned."
                    ),
                    suggestedActions=["Check SLA status", "Send customer update", "Assign team owner"],
                )

            return ChatAgentResponse(
                reply=(
                    f"For {ticket_number}, I would respond with a concise update, confirm the observed impact, "
                    f"and keep {assigned_team} accountable for the next action."
                ),
                suggestedActions=["Generate draft reply", "Add internal note", "Review ticket timeline"],
            )

        if "create" in normalized or "new ticket" in normalized:
            return ChatAgentResponse(
                reply=(
                    f"Sure {user_name}, open Create Ticket, enter the issue title, business impact, priority, "
                    f"and requester name. I will classify it and suggest the right team after it is submitted."
                ),
                suggestedActions=["Open create ticket form", "Choose priority", "Submit ticket"],
            )

        return ChatAgentResponse(
            reply=(
                f"Hi {user_name}, I can help create tickets, explain SLA status, draft customer replies, "
                f"or suggest escalation steps. Share the issue or select a ticket to make my answer more specific."
            ),
            suggestedActions=["Create ticket", "Review SLA queue", "Ask for draft reply"],
        )

    def _classify(self, text: str) -> Classification:
        lower = text.lower()

        if any(keyword in lower for keyword in ["login", "password", "sso", "credential", "mfa"]):
            return Classification(
                category="Authentication",
                team="Identity Support",
                confidence=0.92,
                action="check account lockout, reset history, MFA status, and identity provider sync",
                sources=["KB-AUTH-101 Password reset checklist", "KB-AUTH-204 SSO troubleshooting"],
            )

        if any(keyword in lower for keyword in ["vpn", "network", "wifi", "wi-fi", "latency", "disconnect"]):
            return Classification(
                category="Network",
                team="Network Operations",
                confidence=0.88,
                action="collect VPN logs, network name, client version, and recent disconnect timestamp",
                sources=["KB-NET-009 VPN diagnostics", "KB-NET-044 Office Wi-Fi playbook"],
            )

        if any(keyword in lower for keyword in ["access", "permission", "role", "crm", "provision"]):
            return Classification(
                category="Access Management",
                team="Access Desk",
                confidence=0.86,
                action="verify manager approval, requested role, and least-privilege access scope",
                sources=["KB-IAM-017 Access request policy", "KB-IAM-031 CRM role matrix"],
            )

        if any(keyword in lower for keyword in ["laptop", "screen", "monitor", "driver", "keyboard", "hardware"]):
            return Classification(
                category="Hardware",
                team="Device Support",
                confidence=0.83,
                action="capture the device model, driver version, connected peripherals, and recent update history",
                sources=["KB-DEV-003 Display driver rollback", "KB-DEV-021 Hardware triage"],
            )

        if any(keyword in lower for keyword in ["payroll", "portal", "invoice", "business app", "application"]):
            return Classification(
                category="Business Application",
                team="Business Apps",
                confidence=0.81,
                action="confirm the affected application, user role, timestamp, and exact error message",
                sources=["KB-APP-012 Portal timeout guide", "KB-APP-033 Business app incident checklist"],
            )

        return Classification(
            category="General Support",
            team="Support Desk",
            confidence=0.72,
            action="confirm impact, reproduction steps, urgency, affected users, and any recent changes",
            sources=["KB-GEN-001 Intake checklist"],
        )
