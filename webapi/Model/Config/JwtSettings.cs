using System.ComponentModel.DataAnnotations;

namespace webapi.Model.Config;

public class JwtSettings
{
    [Required, MinLength(32, ErrorMessage = "SecurityKey must be at least 32 characters long.")]
    public string SecurityKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    public int AccessTokenExpirationInMinutes { get; set; } = 60;

    /// <summary>
    /// Домен для cookie авторизации. Пусто — только текущий хост.
    /// В Production задаётся ".aparshukov.ru", чтобы сессию видели поддомены
    /// (например, games.aparshukov.ru).
    /// </summary>
    public string? CookieDomain { get; set; }
}