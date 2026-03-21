using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LoginPolicyRepository(AuthDbContext context) : ILoginPolicyRepository
{
    public async Task<LoginPolicy?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await context.LoginPolicies
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);
    }

    public async Task SaveAsync(LoginPolicy policy, CancellationToken ct = default)
    {
        var existing = await context.LoginPolicies
            .AnyAsync(p => p.UserId == policy.UserId, ct);

        if (!existing)
        {
            await context.LoginPolicies.AddAsync(policy, ct);
        }
        else
        {
            context.LoginPolicies.Update(policy);
        }
    }
}