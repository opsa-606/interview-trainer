using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace InterviewTrainer.Api.Ai;

public record AgentResult(string Answer, List<string> Actions);

public class AgentService
{
    private readonly IChatClient _chat;
    private readonly AgentTools _tools;
    private readonly ILogger<AgentService> _logger;

    public AgentService(IChatClient chat, AgentTools tools, ILogger<AgentService> logger)
    {
        _chat = chat.AsBuilder()
            .UseFunctionInvocation(configure: f =>
                f.MaximumIterationsPerRequest = 5)
            .Build();
        _tools = tools;
        _logger = logger;
    }

    public async Task<AgentResult> RunAsync(string instructions, string userText)
    {
        var options = new ChatClientAgentOptions
        {
            Name = "InterviewTrainerAgent",
            ChatOptions = new ChatOptions
            {
                Instructions = instructions,
                MaxOutputTokens = 500,
                Tools =
                [
                    AIFunctionFactory.Create(_tools.GetToday, "get_today"),
                    AIFunctionFactory.Create(_tools.SearchQuestions, "search_questions"),
                    AIFunctionFactory.Create(_tools.CreateQuestion, "create_question")
                ]
            }
        };

        AIAgent agent = new ChatClientAgent(_chat, options);
        string wrappedRequest = PromptData.Wrap("user_request", userText);

        var timer = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(wrappedRequest);
        _logger.LogInformation(
            "{Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
            "ai-3",
            timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return new AgentResult(response.Text, _tools.Actions);
    }
}