using Manager.Domain.Entities;

namespace Manager.Domain.Repositories;

public interface ICrackRequestRepository
{
    Task<CrackRequest?> GetByIdAsync(Guid requestId);
    Task<CrackRequest> CreateAsync(CrackRequest request);
    Task UpdateAsync(CrackRequest request);
}
