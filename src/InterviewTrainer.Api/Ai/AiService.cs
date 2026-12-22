using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace InterviewTrainer.Api.Ai;

public class AiService
{
    private readonly IChatClient _chat;
    private readonly ILogger<AiService> _logger;
    private readonly string _ai1Prompt;
    private readonly string _ai2Prompt;

    public AiService(IChatClient chat, ILogger<AiService> logger)
    {
        _chat = chat;
        _logger = logger;
        _ai1Prompt = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai1-system.txt"));
        _ai2Prompt = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai2-system.txt"));
    }

    public async Task<string> AskAsync(string instructions, string userText, string feature = "ai")
    {
        var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
        {
            ChatOptions = new ChatOptions
            {
                Instructions = instructions,
                MaxOutputTokens = 500
            }
        });

        var timer = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(userText);
        _logger.LogInformation(
            "{Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
            feature,
            timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return response.Text;
    }

    public async Task<Ai1Result> EvaluateAnswerAsync(string questionText, string userAnswer)
    {
        var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
        {
            Name = "InterviewAnswerEvaluator",
            ChatOptions = new ChatOptions
            {
                Instructions = _ai1Prompt,
                Temperature = 0.2f,
                MaxOutputTokens = 500
            }
        });

        string input = $"Питання: {questionText}\nВідповідь користувача: {userAnswer}";
        string message = PromptData.Wrap("user_text", input);

        var timer = Stopwatch.StartNew();
        AgentResponse<Ai1Result> response = await agent.RunAsync<Ai1Result>(message);
        _logger.LogInformation(
            "{Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
            "ai-1",
            timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return response.Result;
    }

    public async Task<string> AskAi2Async(string context, string question)
    {
        var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
        {
            ChatOptions = new ChatOptions
            {
                Instructions = _ai2Prompt,
                MaxOutputTokens = 500
            }
        });

        string message = PromptData.Wrap("context", context) + "\n" +
                         PromptData.Wrap("question", question);

        var timer = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(message);
        _logger.LogInformation(
            "{Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
            "ai-2",
            timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return response.Text;
    }
}