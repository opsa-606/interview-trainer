# Interview Trainer

An interview trainer web API for candidates who prepare for technical interviews: save questions and own answers, get AI feedback, search own notes with RAG and run a mock-interview AI agent.

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for interview questions and answers (topic and text must be related; sorting A–Z by topic)
- AI-1: answer scoring and feedback (`score` 1–5, `strengths`, `improve`)
- AI-2: RAG search over saved questions and answers (PostgreSQL + pgvector)
- AI-3: AI agent with tools (`get_today`, `search_questions`, `create_question`)

## Architecture

```mermaid
flowchart LR
    User[User / Browser] --> App[ASP.NET Core app, .NET 10]
    App --> Agent[Agent Framework: AI-1, AI-2, AI-3]
    Agent --> Chat[Ollama chat model]
    App --> Embed[Ollama embedding model]
    App --> Db[(PostgreSQL + pgvector)]