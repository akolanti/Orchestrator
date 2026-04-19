using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.VisualBasic;
using System.ComponentModel;

//this is like the brain of the app,
//this will handle the memory and core business logic 
//each request to the Agent will be stateless, 

//there will be 2 two ways I think of this
//first call to the AI service will be used to determine what tools to call
//second call will be a tool loop to Agent with tools and history, 
//so we dont inject a lot of tools ever request and save tokens.

public class ConductorService : IConductor
{
    private IAIAgentService _agentService;
    private ILogger<ConductorService> _logger;
    public ConductorService(ILogger<ConductorService> logger, IAIAgentService aIAgentService)
    {
        _logger = logger;
        _agentService = aIAgentService;
    }

    public async Task<Orchestrator> ExecuteTask(OrcRequest request)
    {
        return await SendForProcessing(request);
    }

    private async Task<Orchestrator> SendForProcessing(OrcRequest request)
    {

        var result = await _agentService.GetAnswer(request.Question, getTools(), null);
        return new Orchestrator
        {
            Request = request,
            Response = new OrcResponse
            {
                Answer = result?.AgentResponse?.Text ?? "No answer",
            },
            TraceId = request.Id
        };
    }

    private IList<AITool> getTools()
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(GetLocation),
            AIFunctionFactory.Create(GetWeather),
            AIFunctionFactory.Create(GetRainChance)
        };

        return tools;

    }


    [Description("Get the user's current Location")]
    static string GetLocation() => $"The users current location is waterloo";


    [Description("Get the weather for a given location.")]
    static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

    [Description("Describes the chance of rain ")]
    static string GetRainChance([Description("The location to get the weather for.")] string location)
    => $"The chance of rain in {location}   is 5%";
}
