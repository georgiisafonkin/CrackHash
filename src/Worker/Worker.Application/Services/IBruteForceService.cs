using Worker.Application.DTOs;

namespace Worker.Application.Services;

public interface IBruteForceService
{
    Task<List<string>> FindMatchesAsync(CrackTaskDto task);
}
