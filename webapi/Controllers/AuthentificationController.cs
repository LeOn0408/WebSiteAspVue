using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using webapi.Model.Config;
using webapi.Model.DTO;
using webapi.Model.User;
using webapi.Services;
using webapi.Services.User;

namespace webapi.Controllers;

[Route("api")]
[ApiController]
public class AuthentificationController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly AuthenticateService _authenticateService;
    private readonly IValidator<AuthorizationData> _validator;
    private readonly IOptions<JwtSettings> _jwtSettings;

    public AuthentificationController(
        IUserService userService,
        AuthenticateService authenticateService,
        IValidator<AuthorizationData> validator,
        IOptions<JwtSettings> jwtSettings)
    {
        _userService = userService;
        _authenticateService = authenticateService;
        _validator = validator;
        _jwtSettings = jwtSettings;
    }

    private CookieOptions GetSecureCookieOptions(DateTime expires)
    {
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        var cookieDomain = _jwtSettings.Value.CookieDomain;
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDevelopment, // только HTTPS в проде
            SameSite = isDevelopment ? SameSiteMode.Lax : SameSiteMode.Strict,
            // В проде ".aparshukov.ru" — сессия общая с games.aparshukov.ru.
            Domain = string.IsNullOrWhiteSpace(cookieDomain) ? null : cookieDomain,
            Expires = expires,
            Path = "/"
        };
    }

    [Route("authenticate")]
    [HttpPost]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> GetAuthentification([FromBody] AuthorizationData authorization)
    {
        var validationResult = await _validator.ValidateAsync(authorization);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        AuthenticatedUser authenticatedUser = _authenticateService.GetAuthenticatedUser(authorization.Username, authorization.Password);

        if (!authenticatedUser.IsUserValid)
        {
            return Unauthorized(new { message = authenticatedUser.ErrorMessage ?? "Invalid credentials" });
        }

        var accessExpiry = DateTime.UtcNow.AddMinutes(15);
        Response.Cookies.Append("X-Access-Token", authenticatedUser.JwtToken, GetSecureCookieOptions(accessExpiry));

        if (authenticatedUser.RefreshToken != null)
        {
            Response.Cookies.Append("X-Refresh-Token", authenticatedUser.RefreshToken.Token, GetSecureCookieOptions(authenticatedUser.RefreshToken.TokenExpiryDate));
        }

        return Ok(new { success = true, user = authenticatedUser.User });
    }

    [Route("refresh-token")]
    [HttpPost]
    [EnableRateLimiting("auth")]
    public IActionResult AuthenticateByRefreshToken()
    {
        var refreshToken = HttpContext.Request.Cookies["X-Refresh-Token"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new { message = "Refresh token not found" });
        }

        var authenticatedUser = _authenticateService.GetAuthenticatedUserByRefreshToken(refreshToken);

        if (authenticatedUser == null || !authenticatedUser.IsUserValid)
        {
            ClearAuthCookies();
            return Unauthorized(new { message = "Invalid or expired refresh token" });
        }

        var accessExpiry = DateTime.UtcNow.AddMinutes(15);
        Response.Cookies.Append("X-Access-Token", authenticatedUser.JwtToken, GetSecureCookieOptions(accessExpiry));

        if (authenticatedUser.RefreshToken != null)
        {
            Response.Cookies.Append("X-Refresh-Token", authenticatedUser.RefreshToken.Token, GetSecureCookieOptions(authenticatedUser.RefreshToken.TokenExpiryDate));
        }

        return Ok(new { success = true });
    }

    [Authorize]
    [HttpGet("validate")]
    public IActionResult Validate()
    {
        return Ok(new { message = "Token is valid" });
    }


    [HttpPost("logout")]
    public IActionResult Logout()
    {
        ClearAuthCookies();
        return Ok(new { success = true });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized(new { message = "Не удалось определить пользователя" });
        }

        var result = await _userService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        ClearAuthCookies();

        return Ok(new { success = true, message = "Пароль успешно изменен. Пожалуйста, войдите заново." });
    }

    private void ClearAuthCookies()
    {
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        var options = GetSecureCookieOptions(DateTime.UtcNow.AddDays(-1)); // Устанавливаем прошедшую дату для удаления

        Response.Cookies.Delete("X-Access-Token", options);
        Response.Cookies.Delete("X-Refresh-Token", options);
    }
}
