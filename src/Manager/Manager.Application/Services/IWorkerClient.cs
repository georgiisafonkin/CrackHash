using Manager.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace Manager.Application.Services;

public interface IWorkerClient
{
    Task SendTaskAsync(string workerUrl, WorkerTaskDto task);
}
