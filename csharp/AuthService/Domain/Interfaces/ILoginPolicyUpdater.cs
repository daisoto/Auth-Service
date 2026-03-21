using Domain.Entities;

namespace Domain.Interfaces;

public interface ILoginPolicyUpdater
{
    void UpdateSuccess(LoginPolicy policy); 
    void UpdateFail(LoginPolicy policy); 
}