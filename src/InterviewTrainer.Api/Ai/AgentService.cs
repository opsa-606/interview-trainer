using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace InterviewTrainer.Api.Ai;

public record AgentResult(string Answer, List<string> Actions);

public class AgentService
{
    private readonly IChatClient _chat;
    private readonly AgentTools _tools;

    public AgentService(IChatClient chat, AgentTools tools)
    {
        // the framework runs the agent loop; we limit it to 5 steps
        _chat = chat.AsBuilder()
            .UseFunctionInvocation(configure: f =>
                f.MaximumIterationsPerRequest = 5)
            .Build();
        _tools = tools;
    }

    public async Task<AgentResult> RunAsync(string instructions, string userText)
    {
        AIAgent agent = new ChatClientAgent(_chat,
            instructions: instructions,
            tools:
            [
                AIFunctionFactory.Create(_tools.GetToday, "get_today"),
                AIFunctionFactory.Create(_tools.SearchQuestions, "search_questions"),
                AIFunctionFactory.Create(_tools.CreateQuestion, "create_question")
            ]);

        AgentResponse response = await agent.RunAsync(userText);
        return new AgentResult(response.Text, _tools.Actions);
    }
}