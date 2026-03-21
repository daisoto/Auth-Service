namespace Domain.Entities;

public class LoginPolicy
{
  public Guid UserId { get; init; }
  public int FailedAttempts { get; set; }
  public DateTime? LockoutEnd { get; set; }
  
  public bool IsLocked => LockoutEnd.HasValue && LockoutEnd.Value > DateTime.UtcNow;
}
