from __future__ import annotations

from datetime import datetime, timezone
from typing import Any, Optional
from uuid import UUID

from pydantic import BaseModel, Field


class AiDraftRequest(BaseModel):
    ticket_id: Optional[UUID] = Field(default=None, alias="ticketId")
    query: str

    class Config:
        populate_by_name = True


class AiDraftResponse(BaseModel):
    category: str
    draft_reply: str = Field(alias="draftReply")
    confidence_score: float = Field(alias="confidenceScore")
    suggested_team: str = Field(alias="suggestedTeam")
    sources: list[str]

    class Config:
        populate_by_name = True


class TicketContext(BaseModel):
    ticket_number: Optional[str] = Field(default=None, alias="ticketNumber")
    title: Optional[str] = None
    description: Optional[str] = None
    status: Optional[str] = None
    priority: Optional[str] = None
    category: Optional[str] = None
    assigned_team: Optional[str] = Field(default=None, alias="assignedTeam")
    due_at: Optional[datetime] = Field(default=None, alias="dueAt")

    class Config:
        populate_by_name = True


class ChatAgentRequest(BaseModel):
    message: str
    ticket_id: Optional[UUID] = Field(default=None, alias="ticketId")
    user_name: str = Field(default="Guest User", alias="userName")
    ticket_context: Optional[dict[str, Any]] = Field(default=None, alias="ticketContext")

    class Config:
        populate_by_name = True


class ChatAgentResponse(BaseModel):
    reply: str
    suggested_actions: list[str] = Field(alias="suggestedActions")
    created_at: datetime = Field(default_factory=lambda: datetime.now(timezone.utc), alias="createdAt")

    class Config:
        populate_by_name = True
