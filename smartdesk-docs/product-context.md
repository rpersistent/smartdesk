# Product Context

SmartDesk is a modular AI-powered ticketing system where ticket lifecycle, SLA tracking, and AI-assisted responses are tightly integrated around a central Ticket entity.

## Product

- Name: SmartDesk
- Tagline: Smarter Ticketing. Faster Resolution.
- Purpose: AI-powered ticketing system for ticket classification, response suggestions, SLA tracking, routing, and escalation.

## Architecture

- React UI for dashboard and ticket workflow.
- .NET API for workflow, business logic, SLA tracking, routing, persistence, and orchestration.
- Python FastAPI AI service for classification, draft replies, confidence scoring, and RAG.
- SQL database for application data.
- Vector database and LLM for RAG-based knowledge retrieval.

## Core Flow

1. User creates a ticket.
2. Ticket is stored in DB.
3. .NET API calls AI service.
4. AI returns category, draft reply, and confidence score.
5. Ticket is updated with SLA and AI metadata.
6. UI displays ticket status, SLA state, assignment, messages, and AI panel.
