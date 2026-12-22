using System.Globalization;
using InterviewTrainer.Api.Models;
using InterviewTrainer.Api.Storage;

var builder = WebApplication.CreateBuilder(args);

var dataPath = Path.Combine(builder.Environment.ContentRootPath, "data", "speed-trainer.json");
builder.Services.AddSingleton(new SpeedTrainerStore(dataPath));

var app = builder.Build();

static (bool IsValid, string Error) ValidateRecord(SpeedTrainerRecord record)
{
    if (string.IsNullOrWhiteSpace(record.Topic))
        return (false, "Поле 'Тема' не може бути порожнім.");
    if (string.IsNullOrWhiteSpace(record.Text))
        return (false, "Поле 'Текст' не може бути порожнім.");
    if (string.IsNullOrWhiteSpace(record.Language))
        return (false, "Поле 'Мова' не може бути порожнім.");

    var topicWords = record.Topic
        .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '-', '—', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
        .Where(w => w.Length >= 3)
        .ToList();

    if (topicWords.Count == 0)
        return (false, "Тема має містити хоча б одне слово (3+ літери).");

    var related = topicWords.Any(word => record.Text.Contains(word, StringComparison.OrdinalIgnoreCase));
    if (!related)
        return (false, "Порушено правило: тема й текст мають бути пов'язані (текст повинен містити хоча б одне слово з теми).");

    return (true, "");
}

app.MapPost("/api/records", (SpeedTrainerRecord input, SpeedTrainerStore store) =>
{
    var validation = ValidateRecord(input);
    if (!validation.IsValid)
        return Results.BadRequest(new { error = validation.Error });

    var items = store.GetAll();
    input.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
    items.Add(input);
    store.SaveAll(items);

    return Results.Created($"/api/records/{input.Id}", input);
});

app.MapGet("/api/records", (SpeedTrainerStore store) =>
{
    var items = store.GetAll();
    try
    {
        var uk = CultureInfo.GetCultureInfo("uk-UA");
        var sorted = items.OrderBy(x => x.Topic, StringComparer.Create(uk, ignoreCase: true)).ToList();
        return Results.Ok(sorted);
    }
    catch
    {
        var sorted = items.OrderBy(x => x.Topic, StringComparer.InvariantCultureIgnoreCase).ToList();
        return Results.Ok(sorted);
    }
});

app.MapPut("/api/records/{id:int}", (int id, SpeedTrainerRecord input, SpeedTrainerStore store) =>
{
    var validation = ValidateRecord(input);
    if (!validation.IsValid)
        return Results.BadRequest(new { error = validation.Error });

    var items = store.GetAll();
    var existing = items.FirstOrDefault(x => x.Id == id);
    if (existing is null)
        return Results.NotFound(new { error = $"Запис із Id={id} не знайдено." });

    existing.Topic = input.Topic;
    existing.Text = input.Text;
    existing.Language = input.Language;
    store.SaveAll(items);

    return Results.Ok(existing);
});

app.MapDelete("/api/records/{id:int}", (int id, SpeedTrainerStore store) =>
{
    var items = store.GetAll();
    var existing = items.FirstOrDefault(x => x.Id == id);
    if (existing is null)
        return Results.NotFound(new { error = $"Запис із Id={id} не знайдено." });

    items.Remove(existing);
    store.SaveAll(items);

    return Results.NoContent();
});

app.Run();