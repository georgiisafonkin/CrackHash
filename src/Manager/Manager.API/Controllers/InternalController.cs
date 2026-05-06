using Manager.Application.DTOs;
using Manager.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Manager.API.Controllers;

[ApiController]
[Route("internal/api/manager/hash/crack")]
public class InternalController : ControllerBase
{
    private readonly ICrackHashService _crackHashService;
    private readonly ILogger<InternalController> _logger;

    public InternalController(ICrackHashService crackHashService, ILogger<InternalController> logger)
    {
        _crackHashService = crackHashService;
        _logger = logger;
    }

    [HttpPatch("request")]
    public async Task<IActionResult> ProcessWorkerResult([FromBody] WorkerResultDto result)
    {
        try
        {
            await _crackHashService.ProcessWorkerResultAsync(result);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing worker result for request {RequestId}", result.RequestId);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
