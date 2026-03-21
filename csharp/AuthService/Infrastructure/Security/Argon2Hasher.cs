using Domain.Interfaces;
using Isopoh.Cryptography.Argon2;

namespace Infrastructure.Security;

public class Argon2Hasher: IPasswordHasher
{
    public string HashPassword(string password)
    {
        return Argon2.Hash(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return Argon2.Verify(password, hash);
    }
}
