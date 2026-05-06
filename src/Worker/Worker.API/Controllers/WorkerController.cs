using Microsoft.AspNetCore.Mvc;
using Worker.Application.DTOs;
using Worker.Application.Services;

namespace Worker.API.Controllers;

[ApiController]
[Route("internal/api/worker/hash/crack")]
public class WorkerController : ControllerBase
{
    private readonly IBruteForceService _bruteForceService;
    private readonly IManagerClient _managerClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WorkerController> _logger;

    public WorkerController(
        IBruteForceService bruteForceService,
        IManagerClient managerClient,
        IConfiguration configuration,
        ILogger<WorkerController> logger)
    {
        _bruteForceService = bruteForceService;
        _managerClient = managerClient;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> ProcessTask([FromBody] CrackTaskDto task)
    {
        try
        {
            _logger.LogInformation(
                "Received task for request {RequestId}, part {PartNumber}/{PartCount}",
                task.RequestId, task.PartNumber, task.PartCount);

            // Process the task asynchronously
            _ = Task.Run(async () =>
            {
                try
                {
                    var found = await _bruteForceService.FindMatchesAsync(task);

                    var result = new WorkerResultDto
                    {
                        RequestId = task.RequestId,
                        PartNumber = task.PartNumber,
                        Found = found
                    };

                    var managerUrl = GetManagerUrl();
                    await _managerClient.SendResultAsync(managerUrl, result);

                    _logger.LogInformation(
                        "Completed task for request {RequestId}, part {PartNumber}, found {Count} matches",
                        task.RequestId, task.PartNumber, found.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing task for request {RequestId}", task.RequestId);
                }
            });

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error receiving task");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    private string GetManagerUrl()
    {
        return _configuration["ManagerUrl"] ?? "http://manager:5000";
    }
}
