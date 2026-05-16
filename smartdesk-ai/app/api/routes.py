from fastapi import APIRouter

from app.models.contracts import AiDraftRequest, AiDraftResponse, ChatAgentRequest, ChatAgentResponse
from app.services.assistant_service import AssistantService

router = APIRouter()
assistant = AssistantService()


@router.get("/health")
def health() -> dict[str, str]:
    return {"status": "healthy", "service": "SmartDesk.AI"}


@router.post("/ai/draft-reply", response_model=AiDraftResponse, response_model_by_alias=True)
def draft_reply(request: AiDraftRequest) -> AiDraftResponse:
    return assistant.draft_reply(request.query)


@router.post("/ai/classify-ticket", response_model=AiDraftResponse, response_model_by_alias=True)
def classify_ticket(request: AiDraftRequest) -> AiDraftResponse:
    return assistant.draft_reply(request.query)


@router.post("/chat/agent", response_model=ChatAgentResponse, response_model_by_alias=True)
def chat_agent(request: ChatAgentRequest) -> ChatAgentResponse:
    return assistant.chat(request.message, request.user_name, request.ticket_context)
