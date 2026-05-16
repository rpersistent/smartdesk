# SmartDesk.AI

Python FastAPI service for ticket classification, draft reply generation, confidence scoring, and RAG-based knowledge retrieval.

## Main Areas

- `app/main.py`: FastAPI application entry point.
- `app/api`: HTTP route modules.
- `app/services`: AI orchestration services.
- `app/rag`: Embedding, retrieval, vector search, and prompt assembly.
- `app/models`: Request/response models.
- `app/config`: Settings and environment configuration.

## Initial Endpoints

- `POST /ai/draft-reply`
- `POST /ai/classify-ticket`
- `POST /chat/agent`
- `GET /health`

## Run

```bash
python3 -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
uvicorn app.main:app --host 0.0.0.0 --port 8000
```
