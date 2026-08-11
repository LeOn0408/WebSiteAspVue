using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using webapi.Model.Config;
using webapi.Model.User;
using webapi.Services.User;

namespace webapi.Controllers
{
    [Route("api")]
    [ApiController]
    public class AuthentificationController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtSettings _jwtSettings;
        private readonly AuthenticateService _authenticateService;
        private readonly IValidator<AuthorizationData> _validator;

        public AuthentificationController(
            IUserService userService,
            AuthenticateService authenticateService,
            IOptions<JwtSettings> jwtSettings,
            IValidator<AuthorizationData> validator)
        {
            _userService = userService;
            _authenticateService = authenticateService;
            _jwtSettings = jwtSettings.Value;
            _validator = validator;
        }

        [Route("authenticate")]
        [HttpPost]
        public async Task<IActionResult> GetAuthentification(AuthorizationData authorization)
        {
            var validationResult = await _validator.ValidateAsync(authorization);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            AuthenticatedUser authenticatedUser = _authenticateService.GetAuthenticatedUser(authorization.Username, authorization.HashPass);

            if (!authenticatedUser.IsUserValid)
            {
                return Unauthorized(authenticatedUser?.ErrorMessage ?? "Token receipt error");
            }
            string? token = authenticatedUser?.JwtToken;
            if (token == null)
            {
                return Unauthorized("Token receipt error");
            }

            var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

            HttpContext.Response.Cookies.Append("X-Access-Token", token, new CookieOptions
            {
                HttpOnly = true,      
                Secure = !isDevelopment,        
                SameSite = isDevelopment ? SameSiteMode.Lax : SameSiteMode.Strict,
                Expires = authenticatedUser?.RefreshToken?.TokenExpiryDate,
                Path = "/"
            });
            return Ok(new
            {
                success = true,
                user = authenticatedUser.User 
            });
        }

        [Route("refresh-token")]
        [HttpPost]
        public ActionResult<AuthenticatedUser> AuthenticateByRefreshToken()
        {
            var token = HttpContext.Request.Cookies["X-Access-Token"];
            if (token is null)
                return Unauthorized("Token not found");
            var authenticatedUser = _authenticateService.GetAuthenticatedUserByRefreshToken(token);
            
            if (authenticatedUser is null || !authenticatedUser.IsUserValid)
                return Unauthorized("Invalid refresh token");
            
            if (!authenticatedUser.IsUserValid)
            {
                return Unauthorized(authenticatedUser.ErrorMessage);
            }

            HttpContext.Response.Cookies.Append("X-Access-Token", authenticatedUser.RefreshToken?.Token ?? string.Empty, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = authenticatedUser.RefreshToken?.TokenExpiryDate,
                Path = "/"
            });
            return Ok(new { success = true });
        }

        [Authorize]
        [HttpGet][Route("validate")]
        public IActionResult Validate()
        {
            return Ok(new { message = "Token is valid"});
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("X-Access-Token");
            return Ok(new { success = true });
        }

        [HttpGet("user/me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            Claim? userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "User ID not found in token" });
            }

            // Получаем пользователя из БД
            var user = _userService.Get(userId);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }

    }
    public record AuthorizationData(string Username, string HashPass);
}
