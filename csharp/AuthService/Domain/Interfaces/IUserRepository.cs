using Domain.Entities;

namespace Domain.Interfaces;

public interface IUserRepository
{
  Task<User?> GetByLoginReadOnlyAsync(string login, CancellationToken ct = default);
    
  Task<bool> ExistsAsync(string login, CancellationToken ct = default);
    
  Task AddAsync(User user, CancellationToken ct = default);
    
  Task UpdateAsync(User user, CancellationToken ct = default);
}
