using System.Text;
using System.Text.Json;
using Manager.Application.DTOs;
using Manager.Application.Services;
using Microsoft.Extensions.Logging;

namespace Manager.Infrastructure.Services;

public class WorkerClient : IWorkerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WorkerClient> _logger;

    public WorkerClient(HttpClient httpClient, ILogger<WorkerClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task SendTaskAsync(string workerUrl, WorkerTaskDto task)
    {
        try
        {
            var json = JsonSerializer.Serialize(task);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{workerUrl}/internal/api/worker/hash/crack", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send task to worker {WorkerUrl}", workerUrl);
            throw;
        }
    }
}
