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
builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<VectorStore>();

builder.Services.AddScoped<AgentTools>();
builder.Services.AddScoped<AgentService>();

var app = builder.Build();

static string BuildFragment(SpeedTrainerRecord record)
{
    return $"Тема: {record.Topic}. Текст питання: {record.Text}. Моя відповідь: {record.Answer}";
}

app.MapPost("/api/ai/reindex", async (SpeedTrainerStore store, EmbeddingService embeddings, VectorStore vectorStore) =>
{
    var records = store.GetAll();
    foreach (var record in records)
    {
        var text = BuildFragment(record);
        var vector = await embeddings.CreateAsync(text);
        await vectorStore.SaveAsync(record.Id, text, vector);
    }

    return Results.Ok(new { indexed = records.Count });
});

app.MapPost("/api/ai/agent", async (AgentRequest request, AgentService agent) =>
{
    string instructions = File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Prompts", "ai3-system.txt"));
    try
    {
        var result = await agent.RunAsync(instructions, request.Text);
        return Results.Ok(result);
    }
    catch (Exception)
    {
        return Results.Problem("AI service is not available.");
    }
});

app.MapPost("/api/ai/ask", async (Ai2Request request, EmbeddingService embeddings, VectorStore vectorStore, AiService ai) =>
{
    try
    {
        var vector = await embeddings.CreateAsync(request.Question);
        var found = await vectorStore.SearchAsync(vector, 3);

        if (found.Count == 0)
        {
            return Results.Ok(new
            {
                answer = "У ваших записах немає відповіді на це запитання.",
                sources = Array.Empty<object>()
            });
        }

        string context = string.Join("\n", found.Select((hit, i) => $"[{i + 1}] {hit.Content}"));
        string answer = await ai.AskAi2Async(context, request.Question);

        var sources = found.Select((hit, i) => new
        {
            index = i + 1,
            recordId = hit.RecordId,
            fragment = hit.Content
        }).ToList();

        return Results.Ok(new { answer, sources });
    }
    catch (HttpRequestException)
    {
        return Results.Problem("AI-функція тимчасово недоступна, спробуйте пізніше (Ollama не запущена).", statusCode: 503);
    }
    catch (TaskCanceledException)
    {
        return Results.Problem("AI-функція не відповіла вчасно, спробуйте пізніше.", statusCode: 504);
    }
    catch (JsonException)
    {
        return Results.Problem("AI-функція повернула некоректний JSON, спробуйте пізніше.", statusCode: 502);
    }
});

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

app.MapPost("/api/records", async (SpeedTrainerRecord request, SpeedTrainerStore store, EmbeddingService embeddings, VectorStore vectorStore) =>
{
    var validation = SpeedTrainerValidator.Validate(request);
    if (!validation.IsValid)
        return Results.BadRequest(new { error = validation.Error });

    var records = store.GetAll();
    request.Id = records.Count == 0 ? 1 : records.Max(x => x.Id) + 1;
    records.Add(request);
    store.SaveAll(records);

    var fragment = BuildFragment(request);
    var vector = await embeddings.CreateAsync(fragment);
    await vectorStore.SaveAsync(request.Id, fragment, vector);

    return Results.Created($"/api/records/{request.Id}", request);
});

app.MapGet("/api/records", (SpeedTrainerStore store) =>
{
    var records = store.GetAll();
    var sorted = SpeedTrainerSorter.SortByTopic(records);
    return Results.Ok(sorted);
});

app.MapPut("/api/records/{id:int}", async (int id, SpeedTrainerRecord request, SpeedTrainerStore store, EmbeddingService embeddings, VectorStore vectorStore) =>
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
    storedRecord.Answer = request.Answer;
    store.SaveAll(records);

    var fragment = BuildFragment(storedRecord);
    var vector = await embeddings.CreateAsync(fragment);
    await vectorStore.SaveAsync(storedRecord.Id, fragment, vector);

    return Results.Ok(storedRecord);
});

app.MapDelete("/api/records/{id:int}", async (int id, SpeedTrainerStore store, VectorStore vectorStore) =>
{
    var records = store.GetAll();
    var storedRecord = records.FirstOrDefault(x => x.Id == id);
    if (storedRecord is null)
        return Results.NotFound(new { error = $"Запис із Id={id} не знайдено." });

    records.Remove(storedRecord);
    store.SaveAll(records);
    await vectorStore.DeleteAsync(id);

    return Results.NoContent();
});

app.Run();