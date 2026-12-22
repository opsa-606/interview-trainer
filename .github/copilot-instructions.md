# Project
Name: interview-trainer (Варіант 14 — Тренажер швидкості)
Purpose: Тренажер швидкості для практики швидкого набору вправ із темами, текстом та мовою.

# Tech stack
- Language: C#
- Framework: ASP.NET Core Web API
- Data storage: JSON file (src/InterviewTrainer.Api/data/speed-trainer.json)

# Rules
- Make small changes: one user story per request.
- Do not add new libraries without asking.
- Never put passwords or API keys in code.
- Use clear English names for classes, methods and variables.
- After each change, list the changed files and explain them briefly.
- Validation rule (Variant 14): Тема й текст пов'язані — обидва поля непорожні, і текст містить хоча б одне слово з теми (3+ літери, без урахування регістру).
- Default sorting: за темою (А–Я).