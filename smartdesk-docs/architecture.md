# Architecture

```txt
React UI
  -> .NET API
      -> SQL Database
      -> Python AI Service
          -> Vector DB + LLM
```

The .NET API owns workflow and business rules. The Python AI service owns classification, draft response generation, and RAG.
