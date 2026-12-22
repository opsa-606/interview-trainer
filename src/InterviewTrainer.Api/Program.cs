using InterviewTrainer.Api.Models;
using InterviewTrainer.Api.Storage;
using InterviewTrainer.Api.Validation;

var builder = WebApplication.CreateBuilder(args);

var storageFilePath = Path.Combine(builder.Environment.ContentRootPath, "data", "speed-trainer.json");
builder.Services.AddSingleton(new SpeedTrainerStore(storageFilePath));

var app = builder.Build();

app.MapPost("/api/records", (SpeedTrainerRecord request, SpeedTrainerStore store) =>
{
    var validation = SpeedTrainerValidator.Validate(request);
    if (!validation.IsValid)
        return Results.BadRequest(new { error = validation.Error });

    var records = store.GetAll();
    request.Id = records.Count == 0 ? 1 : records.Max(x => x.Id) + 1;
    records.Add(request);
    store.SaveAll(records);

    return Results.Created($"/api/records/{request.Id}", request);
});

app.MapGet("/api/records", (SpeedTrainerStore store) =>
{
    var records = store.GetAll();
    try
    {
        var uk = System.Globalization.CultureInfo.GetCultureInfo("uk-UA");
        var sorted = records.OrderBy(x => x.Topic, StringComparer.Create(uk, ignoreCase: true)).ToList();
        return Results.Ok(sorted);
    }
    catch
    {
        var sorted = records.OrderBy(x => x.Topic, StringComparer.InvariantCultureIgnoreCase).ToList();
        return Results.Ok(sorted);
    }
});

app.MapPut("/api/records/{id:int}", (int id, SpeedTrainerRecord request, SpeedTrainerStore store) =>
{
    var records = store.GetAll();
    var storedRecord = records.FirstOrDefault(x => x.Id == id);
    if (storedRecord is null)
        return Results.NotFound(new { error = $"Запис із Id={id} не знайдено." });

    var validation = SpeedTrainerValidator.Validate(request);
    if (!validation.IsValid)
        return Results.BadRequest(new { error = validation.Error });

    storedRecord.Topic = request.Topic;
    storedRecord.Text = request.Text;
    storedRecord.Language = request.Language;
    store.SaveAll(records);

    return Results.Ok(storedRecord);
});

app.MapDelete("/api/records/{id:int}", (int id, SpeedTrainerStore store) =>
{
    var records = store.GetAll();
    var storedRecord = records.FirstOrDefault(x => x.Id == id);
    if (storedRecord is null)
        return Results.NotFound(new { error = $"Запис із Id={id} не знайдено." });

    records.Remove(storedRecord);
    store.SaveAll(records);

    return Results.NoContent();
});

app.Run();