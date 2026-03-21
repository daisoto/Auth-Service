using Application.Common;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService(
    IUserRepository userRepository,
    ILoginPolicyRepository policyRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork,
    ILoginPolicyUpdater loginPolicyUpdater)
{
    public async Task<Result> RegisterAsync(string login, string password)
    {
        if (await userRepository.ExistsAsync(login))
        {
            return Result.Failure("User already exists.");
        }

        var hash = passwordHasher.HashPassword(password);

        var user = new User 
        { 
            Id = Guid.NewGuid(), 
            Login = login, 
            PasswordHash = hash,
            IsActive = true 
        };

        await userRepository.AddAsync(user);
        await unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<Guid>> LoginAsync(string login, string password)
    {
        var user = await userRepository.GetByLoginReadOnlyAsync(login);
        if (user == null)
        {
            return Result<Guid>.Failure("Invalid login or password.");
        }

        var policy = await policyRepository.GetByUserIdAsync(user.Id) 
                     ?? new LoginPolicy { UserId = user.Id };

        if (policy.IsLocked)
        {
            return Result<Guid>.Failure($"Account is locked until {policy.LockoutEnd}");
        }

        var isPasswordValid = passwordHasher.VerifyPassword(password, user.PasswordHash);

        if (!isPasswordValid)
        {
            loginPolicyUpdater.UpdateFail(policy);
            await policyRepository.SaveAsync(policy);
            await unitOfWork.SaveChangesAsync();
            
            return Result<Guid>.Failure("Invalid login or password.");
        }

        if (policy.FailedAttempts > 0)
        {
            loginPolicyUpdater.UpdateSuccess(policy);
            await policyRepository.SaveAsync(policy);
            await unitOfWork.SaveChangesAsync();
        }

        return Result<Guid>.Success(user.Id);
    }
}
