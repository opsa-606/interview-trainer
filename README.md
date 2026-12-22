# Interview Trainer

An interview trainer web API for candidates who prepare for technical interviews: save questions and own answers, get AI feedback, search own notes with RAG and run a mock-interview AI agent.

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for interview questions and answers (topic and text must be related; sorting A–Z by topic)
- AI-1: answer scoring and feedback (`score` 1–5, `strengths`, `improve`)
- AI-2: RAG search over saved questions and answers (PostgreSQL + pgvector)
- AI-3: AI agent with tools (`get_today`, `search_questions`, `create_question`)

## Tech stack
C#, ASP.NET Core Web API, PostgreSQL + pgvector (Docker `ragdb-opsa`), Ollama (`qwen3:4b-instruct`, `embeddinggemma`), xUnit

## How to run
1. `docker run -d --name ragdb-opsa -e POSTGRES_PASSWORD=postgres -p 5433:5432 pgvector/pgvector:pg17`
2. `docker exec ragdb-opsa psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"`
3. `docker exec ragdb-opsa psql -U postgres -c "CREATE TABLE IF NOT EXISTS record_embeddings (record_id int PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"`
4. `dotnet user-secrets set "ConnectionStrings:Rag" "Host=localhost;Port=5433;Username=postgres;Password=postgres;Database=postgres" --project src\InterviewTrainer.Api\InterviewTrainer.Api.csproj`
5. `ollama pull qwen3:4b-instruct` and `ollama pull embeddinggemma`
6. `dotnet run --project src\InterviewTrainer.Api --urls http://localhost:5000`

## Tests
```bash
dotnet test tests/InterviewTrainer.Tests