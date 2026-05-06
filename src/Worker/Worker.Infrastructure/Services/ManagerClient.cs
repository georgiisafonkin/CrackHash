using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Worker.Application.DTOs;
using Worker.Application.Services;

namespace Worker.Infrastructure.Services;

public class ManagerClient : IManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ManagerClient> _logger;

    public ManagerClient(HttpClient httpClient, ILogger<ManagerClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task SendResultAsync(string managerUrl, WorkerResultDto result)
    {
        try
        {
            var json = JsonSerializer.Serialize(result);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PatchAsync($"{managerUrl}/internal/api/manager/hash/crack/request", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send result to manager {ManagerUrl}", managerUrl);
            throw;
        }
    }
}
