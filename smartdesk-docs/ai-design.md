# AI Design

SmartDesk AI uses RAG:

1. Convert the ticket query into an embedding.
2. Search similar knowledge base content.
3. Send retrieved context and the ticket query to an LLM.
4. Return category, draft reply, and confidence score.

AI should assist human agents, not become the final decision authority.
