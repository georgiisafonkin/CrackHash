using Manager.Application.DTOs;
using Manager.Domain.Entities;
using Manager.Domain.Repositories;

namespace Manager.Application.Services;

public class CrackHashService : ICrackHashService
{
    private readonly ICrackRequestRepository _repository;
    private readonly IWorkerClient _workerClient;
    private const int PartCount = 3;
    private const int RequestTimeoutMinutes = 30;

    public CrackHashService(
        ICrackRequestRepository repository,
        IWorkerClient workerClient)
    {
        _repository = repository;
        _workerClient = workerClient;
    }

    public async Task<CrackHashResponseDto> CreateCrackRequestAsync(CrackHashRequestDto request)
    {
        var crackRequest = new CrackRequest
        {
            RequestId = Guid.NewGuid(),
            Hash = request.Hash,
            MaxLength = request.MaxLength,
            Status = CrackRequestStatus.InProgress,
            CreatedAt = DateTime.UtcNow,
            PartStatuses = new Dictionary<int, bool>()
        };

        for (int i = 0; i < PartCount; i++)
        {
            crackRequest.PartStatuses[i] = false;
        }

        await _repository.CreateAsync(crackRequest);

        // Dispatch tasks to workers
        var workerUrls = GetWorkerUrls();
        var tasks = new List<Task>();

        for (int i = 0; i < PartCount && i < workerUrls.Count; i++)
        {
            var task = new WorkerTaskDto
            {
                RequestId = crackRequest.RequestId,
                Hash = request.Hash,
                Alphabet = "abcdefghijklmnopqrstuvwxyz0123456789",
                MaxLength = request.MaxLength,
                PartNumber = i,
                PartCount = PartCount
            };

            var workerUrl = workerUrls[i];
            tasks.Add(_workerClient.SendTaskAsync(workerUrl, task).ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    // Handle worker failure
                    _ = Task.Run(async () => await HandleWorkerFailure(crackRequest.RequestId, i));
                }
            }));
        }

        // Start timeout monitoring
        _ = Task.Run(async () => await MonitorRequestTimeout(crackRequest.RequestId));

        return new CrackHashResponseDto { RequestId = crackRequest.RequestId };
    }

    public async Task<CrackStatusResponseDto> GetStatusAsync(Guid requestId)
    {
        var request = await _repository.GetByIdAsync(requestId);
        if (request == null)
        {
            return new CrackStatusResponseDto
            {
                Status = "ERROR",
                Data = null
            };
        }

        return new CrackStatusResponseDto
        {
            Status = request.Status switch
            {
                CrackRequestStatus.InProgress => "IN_PROGRESS",
                CrackRequestStatus.Ready => "READY",
                CrackRequestStatus.Error => "ERROR",
                _ => "ERROR"
            },
            Data = request.FoundStrings
        };
    }

    public async Task ProcessWorkerResultAsync(WorkerResultDto result)
    {
        var request = await _repository.GetByIdAsync(result.RequestId);
        if (request == null || request.Status != CrackRequestStatus.InProgress)
        {
            return;
        }

        // Mark part as completed
        request.PartStatuses[result.PartNumber] = true;

        // Add found strings
        if (result.Found.Any())
        {
            if (request.FoundStrings == null)
            {
                request.FoundStrings = new List<string>();
            }
            request.FoundStrings.AddRange(result.Found);
        }

        // Check if all parts are completed
        if (request.PartStatuses.Values.All(x => x))
        {
            request.Status = request.FoundStrings != null && request.FoundStrings.Any()
                ? CrackRequestStatus.Ready
                : CrackRequestStatus.Error;
            request.CompletedAt = DateTime.UtcNow;
        }

        await _repository.UpdateAsync(request);
    }

    private List<string> GetWorkerUrls()
    {
        return new List<string>
        {
            "http://worker1:5000",
            "http://worker2:5000",
            "http://worker3:5000"
        };
    }

    private async Task HandleWorkerFailure(Guid requestId, int partNumber)
    {
        var request = await _repository.GetByIdAsync(requestId);
        if (request != null && request.Status == CrackRequestStatus.InProgress)
        {
            request.PartStatuses[partNumber] = true; // Mark as done (failed)
            await _repository.UpdateAsync(request);
        }
    }

    private async Task MonitorRequestTimeout(Guid requestId)
    {
        await Task.Delay(TimeSpan.FromMinutes(RequestTimeoutMinutes));

        var request = await _repository.GetByIdAsync(requestId);
        if (request != null && request.Status == CrackRequestStatus.InProgress)
        {
            request.Status = CrackRequestStatus.Error;
            request.CompletedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(request);
        }
    }
}
