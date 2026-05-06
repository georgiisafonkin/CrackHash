using Worker.Application.DTOs;

namespace Worker.Application.Services;

public interface IManagerClient
{
    Task SendResultAsync(string managerUrl, WorkerResultDto result);
}
