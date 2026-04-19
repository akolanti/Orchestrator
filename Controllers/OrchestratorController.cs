using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/v1/orchestra")]
public class OrchestratorController : ControllerBase
{

    private readonly ILogger<OrchestratorController> _logger;

    private readonly IConductor _conductor;
    public OrchestratorController(ILogger<OrchestratorController> logger, IConductor conductor)
    {
        _logger = logger;
        _conductor = conductor;
    }


    [HttpPost(Name = "orchestrate")]
    public async Task<Orchestrator> Post([FromBody] OrcRequest request)
    {
        //once a request comes in, 
        //it will sent to the Logic Station 
        //where an agent will be spawned and will perform the work asked

        request = new OrcRequest
        {
            Question = request.Question,
            Id = Guid.NewGuid().ToString()
        };



        return await _conductor.ExecuteTask(request);

    }

}