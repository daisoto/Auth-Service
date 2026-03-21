using Domain.Entities;

namespace Domain.Interfaces;

public interface ILoginPolicyRepository
{
  Task<LoginPolicy?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    
  Task SaveAsync(LoginPolicy policy, CancellationToken ct = default);
}
