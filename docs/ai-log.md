# Журнал роботи з AI (День 2, Варіант 14 — Тренажер швидкості)

| Step | Prompt (short) | What AI did | What I fixed |
|---|---|---|---|
| 3 | Створи rules для проєкту під Варіант 14 | Згенерував `.github/copilot-instructions.md` зі стеком C#, правилом перевірки та сортуванням | Уточнив правило «тема й текст пов'язані» та сортування за темою (А–Я) |
| 4 | Створи skill `add-crud-feature` | Створив `.github/skills/add-crud-feature/SKILL.md` за форматом | Перевірив frontmatter `name` і `description` |
| 5 | Підключи MCP Microsoft Learn | Створив `.vscode/mcp.json` з HTTP-сервером Microsoft Learn | Перевірив підключення сервера в агентному режимі |
| 6 | Додай hook журналу інструментів | Створив `.github/hooks/log-tools.json` і додав `ai-tools.log` у `.gitignore` | Перевірив запис часу в `ai-tools.log` і відсутність файлу в git |
| 8–9 | Реалізуй модель, JSON-сховище та 4 CRUD-функції | Створив `SpeedTrainerRecord`, `SpeedTrainerStore` і ендпоінти `POST`, `GET`, `PUT`, `DELETE` | Виправив перевірку зв’язку теми й тексту та сортування за темою А–Я |
| 3 (День 3) | Зроби рев'ю коду додавання запису | AI вказав на відсутність ліміту довжини полів (підтверджено) та помилково заявив, що немає перевірки на порожній Topic через IsNullOrWhiteSpace | Підтверджене зауваження додав у code-review.md з позначкою (AI); хибне відхилив, бо перевірка IsNullOrWhiteSpace у коді вже є |