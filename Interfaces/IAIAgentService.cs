using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

public interface IAIAgentService
{
    public Task<AgentResult> GetAnswer(string question);

    public Task<AgentResult> GetAnswer(string question, IList<AITool> tools, AgentSession session);
}