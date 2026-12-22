using System.Text.Json;
using InterviewTrainer.Api.Ai;
using InterviewTrainer.Api.Models;
using InterviewTrainer.Api.Sorting;
using InterviewTrainer.Api.Storage;
using InterviewTrainer.Api.Validation;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

var storageFilePath = Path.Combine(builder.Environment.ContentRootPath, "data", "speed-trainer.json");
builder.Services.AddSingleton(new SpeedTrainerStore(storageFilePath));

builder.Services.AddSingleton<IChatClient>(_ =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["Ollama:Endpoint"]!),
        Timeout = TimeSpan.FromMinutes(3)
    };
    return new OllamaApiClient(http, builder.Configuration["Ollama:ChatModel"]!);
});
builder.Services.AddSingleton<AiService>();

var app = builder.Build();

app.MapPost("/api/ai/evaluate", async (Ai1Request request, AiService ai) =>
{
    try
    {
        var result = await ai.EvaluateAnswerAsync(request.QuestionText, request.UserAnswer);

        if (result.Score < 1 || result.Score > 5 ||
            string.IsNullOrWhiteSpace(result.Strengths) ||
            string.IsNullOrWhiteSpace(result.Improve))
        {
            return Results.Problem(
                "AI-функція повернула неповні або некоректні дані, спробуйте пізніше.",
                statusCode: 422);
        }

        return Results.Ok(result);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            "AI-функція тимчасово недоступна, спробуйте пізніше (Ollama не запущена).",
            statusCode: 503);
    }
    catch (TaskCanceledException)
    {
        return Results.Problem(
            "AI-функція не відповіла вчасно, спробуйте пізніше.",
            statusCode: 504);
    }
    catch (JsonException)
    {
        return Results.Problem(
            "AI-функція повернула некоректний JSON, спробуйте пізніше.",
            statusCode: 502);
    }
});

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
    var sorted = SpeedTrainerSorter.SortByTopic(records);
    return Results.Ok(sorted);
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