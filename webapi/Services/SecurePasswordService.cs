using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace webapi.Services;

public class SecurePasswordService
{
    // Встроенный хэшер ASP.NET Core (использует PBKDF2 с HMAC-SHA256 и уникальной солью)
    private readonly PasswordHasher<object> _hasher = new PasswordHasher<object>();

    public string Hash(string password)
    {
        return _hasher.HashPassword(null, password);
    }

    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(null, hashedPassword, providedPassword);
        return result == PasswordVerificationResult.Success;
    }
}
