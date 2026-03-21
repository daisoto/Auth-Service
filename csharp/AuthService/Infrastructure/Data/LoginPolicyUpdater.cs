using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Data;

public class LoginPolicyUpdater: ILoginPolicyUpdater
{
    public void UpdateSuccess(LoginPolicy policy)
    {
        policy.FailedAttempts = 0;
        policy.LockoutEnd = null;
    }

    public void UpdateFail(LoginPolicy policy)
    {
        policy.FailedAttempts += 1;
        policy.LockoutEnd = policy.FailedAttempts > 4
            ? DateTime.UtcNow.AddMinutes(15)
            : null;
    }
}