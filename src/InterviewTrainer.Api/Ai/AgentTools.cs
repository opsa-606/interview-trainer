using System.ComponentModel;
using InterviewTrainer.Api.Models;
using InterviewTrainer.Api.Storage;
using InterviewTrainer.Api.Validation;

namespace InterviewTrainer.Api.Ai;

public class AgentTools
{
    private readonly EmbeddingService _embeddings;
    private readonly VectorStore _vectorStore;
    private readonly SpeedTrainerStore _store;

    public List<string> Actions { get; } = new();

    public AgentTools(EmbeddingService embeddings, VectorStore vectorStore, SpeedTrainerStore store)
    {
        _embeddings = embeddings;
        _vectorStore = vectorStore;
        _store = store;
    }

    [Description("Returns today's date in the format yyyy-MM-dd.")]
    public string GetToday()
    {
        string today = DateTime.Today.ToString("yyyy-MM-dd");
        Actions.Add($"get_today() -> {today}");
        return PromptData.Wrap("tool_result", today);
    }

    [Description("Finds saved interview questions similar to the query. Returns id and up to 3 records.")]
    public async Task<string> SearchQuestions(
        [Description("What to search for")] string query)
    {
        Actions.Add($"search_questions({query})");
        float[] vector = await _embeddings.CreateAsync(query);
        var found = await _vectorStore.SearchAsync(vector, 3);

        string result = found.Count == 0
            ? "No questions found."
            : string.Join("\n", found.Select(hit => $"{hit.RecordId}: {hit.Content}"));

        return PromptData.Wrap("tool_result", result);
    }

    [Description("Creates a new interview question with my answer. topic is required, " +
        "text must be related to topic and at least 3 characters, answer is my answer.")]
    public async Task<string> CreateQuestion(
        [Description("Question topic")] string topic,
        [Description("Question text")] string text,
        [Description("My answer to the question")] string answer)
    {
        Actions.Add($"create_question({topic})");

        var record = new SpeedTrainerRecord
        {
            Topic = topic,
            Text = text,
            Answer = answer,
            Language = "uk"
        };

        var validation = SpeedTrainerValidator.Validate(record);
        if (!validation.IsValid)
        {
            Actions.Add($"create_question({topic}) -> error: {validation.Error}");
            return PromptData.Wrap("tool_result", $"Error: {validation.Error}");
        }

        var records = _store.GetAll();
        record.Id = records.Count == 0 ? 1 : records.Max(x => x.Id) + 1;
        records.Add(record);
        _store.SaveAll(records);

        string fragment = $"Тема: {record.Topic}. Текст питання: {record.Text}. Моя відповідь: {record.Answer}";
        float[] vector = await _embeddings.CreateAsync(fragment);
        await _vectorStore.SaveAsync(record.Id, fragment, vector);

        Actions.Add($"create_question({topic}) -> created id {record.Id}");
        return PromptData.Wrap("tool_result", $"Created question with id {record.Id}.");
    }
}