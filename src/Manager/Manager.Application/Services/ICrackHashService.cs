using Manager.Application.DTOs;

namespace Manager.Application.Services;

public interface ICrackHashService
{
    Task<CrackHashResponseDto> CreateCrackRequestAsync(CrackHashRequestDto request);
    Task<CrackStatusResponseDto> GetStatusAsync(Guid requestId);
    Task ProcessWorkerResultAsync(WorkerResultDto result);
}
