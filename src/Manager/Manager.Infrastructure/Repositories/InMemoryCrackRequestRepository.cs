using System.Collections.Concurrent;
using Manager.Domain.Entities;
using Manager.Domain.Repositories;

namespace Manager.Infrastructure.Repositories;

public class InMemoryCrackRequestRepository : ICrackRequestRepository
{
    private readonly ConcurrentDictionary<Guid, CrackRequest> _requests = new();

    public Task<CrackRequest?> GetByIdAsync(Guid requestId)
    {
        _requests.TryGetValue(requestId, out var request);
        return Task.FromResult<CrackRequest?>(request);
    }

    public Task<CrackRequest> CreateAsync(CrackRequest request)
    {
        _requests.TryAdd(request.RequestId, request);
        return Task.FromResult(request);
    }

    public Task UpdateAsync(CrackRequest request)
    {
        _requests.AddOrUpdate(request.RequestId, request, (key, oldValue) => request);
        return Task.CompletedTask;
    }
}
