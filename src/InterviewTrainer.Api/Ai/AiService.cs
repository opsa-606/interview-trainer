using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace InterviewTrainer.Api.Ai;

public class AiService
{
    private readonly IChatClient _chat;
    private readonly string _ai1Prompt;

    public AiService(IChatClient chat)
    {
        _chat = chat;
        _ai1Prompt = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai1-system.txt"));
    }

    public async Task<string> AskAsync(string instructions, string userText)
    {
        AIAgent agent = _chat.AsAIAgent(instructions: instructions);
        AgentResponse response = await agent.RunAsync(userText);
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
                Temperature = 0.2f
            }
        });

        string input = $"Питання: {questionText}\nВідповідь користувача: {userAnswer}";
        AgentResponse<Ai1Result> response = await agent.RunAsync<Ai1Result>(input);
        return response.Result;
    }
}