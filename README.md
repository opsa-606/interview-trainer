# Interview Trainer (Тренажер співбесід)

Веб-застосунок для кандидата на посаду, який готується до співбесіди. Користувач збирає власну базу питань, записує свої відповіді, а AI оцінює відповіді та дає поради, що покращити. Це розв’язує проблему підготовки «наосліп»: людина не знає, наскільки добре вона відповідає і де її слабкі місця.

## MVP features

* Додавання питання для співбесіди (тема, текст)
* Перегляд списку збережених питань
* Редагування й видалення питань
* Запис власної відповіді на питання
* Оцінка відповіді від AI (оцінка від 1 до 5 і порада, що покращити)

## AI features (planned)

* AI-1: оцінює мою відповідь і дає відгук (оцінка, що покращити)
* AI-2: відповідає на запитання за моїми збереженими питаннями й відповідями
* AI-3: за запитом «Проведи пробну співбесіду з …» вибирає питання з моєї бази та зберігає результат

## Technologies

* Client: веб-сторінка (HTML, CSS, JavaScript)
* Server: Python, Flask
* Database: SQLite
* AI service: мовна модель (LLM) через API; провайдера буде обрано на занятті дня 4. Ключ доступу зберігається лише на сервері, у файлі .env

## Варіант 14 — Тренажер швидкості
- Поля: Id, Topic (тема), Text (текст), Language (мова)
- Правило перевірки: тема й текст пов'язані (текст має містити хоча б одне слово з теми, обидва поля непорожні)
- Сортування: за темою (А–Я)
## Запуск AI-1
1. Встановіть Ollama та завантажте модель: `ollama pull qwen3:4b-instruct`
2. Переконайтеся, що Ollama працює на `http://localhost:11434`
3. Запустіть API та використовуйте `POST /api/ai/evaluate`

## Запуск RAG (День 5)
1. `ollama pull embeddinggemma`
2. `docker run -d --name ragdb-opsa -e POSTGRES_PASSWORD=postgres -p 5433:5432 pgvector/pgvector:pg17`
3. `docker exec ragdb-opsa psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"`
4. `docker exec ragdb-opsa psql -U postgres -c "CREATE TABLE IF NOT EXISTS record_embeddings (record_id int PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"`
5. `dotnet user-secrets set "ConnectionStrings:Rag" "Host=localhost;Port=5433;Username=postgres;Password=postgres;Database=postgres" --project src\InterviewTrainer.Api\InterviewTrainer.Api.csproj`
6. `POST /api/ai/reindex` — індексація; `POST /api/ai/ask` — питання до AI-2.

## AI-3 agent (День 6)
- `POST /api/ai/agent` — запит до AI-агента: `{ "text": "..." }`.
- Інструменти: `get_today`, `search_questions(query)`, `create_question(topic, text, answer)`.
- Цикл агента обмежено 5 ітераціями (`MaximumIterationsPerRequest = 5`).
- Приклад: `"Проведи пробну співбесіду з ООП і збережи нове питання з моєю відповіддю"`.

## Надійність і безпека AI (День 7)
- Секрети: пароль БД зберігається в User Secrets; ключів і паролів у репозиторії немає.
- Ollama слухає локально `127.0.0.1:11434`.
- Таймаути й повторні спроби: `AddStandardResilienceHandler` (AttemptTimeout 90s, TotalRequestTimeout 4m, MaxRetryAttempts 2).
- Обмеження: `MaxOutputTokens = 500`; ввід до 1000 символів (запит агента/питання) і до 4000 (довга відповідь AI-1); rate limiting 10 запитів/хв → `429`.
- Помилки AI: недоступність моделі → `503` з повідомленням, застосунок не падає.
- Захист від prompt injection: дані обгортаються в теги `<user_text>`, `<context>`, `<question>`, `<user_request>`, `<tool_result>`; у системних промптах розділ `SECURITY` і `/no_think`.
- Логування: кожен виклик моделі логує feature, час у мс і токени (input/output).
- Набір оцінювання AI-1: `GET /ai/eval` (Development) читає `Eval/ai1-cases.json` (5 випадків), pass rate у `docs/ai-log.md`.



