using Manager.Application.DTOs;
using Manager.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Manager.API.Controllers;

[ApiController]
[Route("api/hash")]
public class HashController : ControllerBase
{
    private readonly ICrackHashService _crackHashService;
    private readonly ILogger<HashController> _logger;

    public HashController(ICrackHashService crackHashService, ILogger<HashController> logger)
    {
        _crackHashService = crackHashService;
        _logger = logger;
    }

    [HttpPost("crack")]
    public async Task<ActionResult<CrackHashResponseDto>> CrackHash([FromBody] CrackHashRequestDto request)
    {
        try
        {
            var response = await _crackHashService.CreateCrackRequestAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating crack request");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("status")]
    public async Task<ActionResult<CrackStatusResponseDto>> GetStatus([FromQuery] Guid requestId)
    {
        try
        {
            var response = await _crackHashService.GetStatusAsync(requestId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting status for request {RequestId}", requestId);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
