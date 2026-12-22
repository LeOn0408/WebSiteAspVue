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

    public static bool IsLegacySha256(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash) || hash.Length != 64) return false;

        foreach (var ch in hash)
        {
            if (!Uri.IsHexDigit(ch)) return false;
        }

        return true;
    }

    // Старые пароли хранились как SHA-256 в hex. Проверяем оба варианта,
    // которые мог записать прежний бэкенд: SHA256(пароль) и SHA256(SHA256(пароль)).
    public bool VerifyLegacySha256(string storedHash, string providedPassword)
    {
        if (!IsLegacySha256(storedHash)) return false;

        var first = Sha256Hex(providedPassword);
        var second = Sha256Hex(first);

        return FixedTimeEquals(storedHash, first) || FixedTimeEquals(storedHash, second);
    }

    private static string Sha256Hex(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        if (left.Length != right.Length) return false;

        var leftBytes = Encoding.ASCII.GetBytes(left.ToLowerInvariant());
        var rightBytes = Encoding.ASCII.GetBytes(right.ToLowerInvariant());
        return CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
