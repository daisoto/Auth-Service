namespace Domain.Entities;

public class User
{
  public Guid Id { get; init; }
  public string Login { get; set; } = string.Empty;
  public string PasswordHash { get; set; } = string.Empty;
  public bool IsActive { get; set; }
}
