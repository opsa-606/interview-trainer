using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace InterviewTrainer.Api.Ai;

public class AiService
{
    private readonly IChatClient _chat;

    public AiService(IChatClient chat)
    {
        _chat = chat;
    }

    public async Task<string> AskAsync(string instructions, string userText)
    {
        AIAgent agent = _chat.AsAIAgent(instructions: instructions);
        AgentResponse response = await agent.RunAsync(userText);
        return response.Text;
    }
}