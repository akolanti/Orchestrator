using Microsoft.Agents;
using OpenAI;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI;


//my idea here is to have this init only once and be stateless
//the actualt history and context will be given by the conductor
//I can make this stateless with this design



public class AIService : IAIAgentService
{

    private IConfigurationSection config { get; set; }
    private HttpClient httpClient { get; set; }
    private IChatClient _chatClient { get; set; }
    ILogger<AIService> _logger;
    public AIService(ILogger<AIService> logger, IConfiguration configuration)
    {
        _logger = logger;

        config = configuration.GetSection("AIService").GetSection("OpenRouter");
        init();
    }

    private void init()
    {
        //config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AIService").GetSection("OpenRouter");
        var client = new OpenAIClient(new ApiKeyCredential(config["ApiKey"]),
   new OpenAIClientOptions { Endpoint = new Uri(config["Endpoint"]) });

        _chatClient = client.GetChatClient(config["Model"]).AsIChatClient();
    }

    public async Task<AgentResult> GetAnswer(string question)
    {
        var agent = initAgent();
        return new AgentResult { AgentResponse = await agent.RunAsync(question) };
    }

    private AIAgent initAgent(IList<AITool>? tools = null)
    {
        string instructions = "You are an assistant that answers questions.";

        //client bro
        return _chatClient.AsAIAgent(name: "OrchestratorAgent", tools: tools, instructions: instructions);
    }

    public async Task<AgentResult> GetAnswer(string question, IList<AITool> tools, AgentSession session)
    {
        var agent = initAgent(tools);
        if (session == null)
        {
            session = await agent.CreateSessionAsync();
        }

        // Implementation for GetAnswer with tools and session

        return new AgentResult
        {
            AgentResponse = await agent.RunAsync(question, session),
            Session = session
        };

    }

}