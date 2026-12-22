using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using webapi.Model.Config;
using webapi.Model.DTO;
using webapi.Model.Entities;
using webapi.Model.User;


namespace webapi.Services.User;

public class AuthenticateService
{
    private readonly IConfiguration _configuration;
    private readonly DataContext _applicationContext;
    private readonly JwtSettings _jwtSettings;
    private readonly SecurePasswordService _passwordService;

    public AuthenticateService(
        IConfiguration configuration,
        DataContext applicationContext,
        IOptions<JwtSettings> jwtSettings,
        SecurePasswordService passwordService)
    {
        _configuration = configuration;
        _applicationContext = applicationContext;
        _jwtSettings = jwtSettings.Value;
        _passwordService = passwordService;
    }

    public AuthenticatedUser GetAuthenticatedUser(string login, string plainTextPassword)
    {
        var userEntity = _applicationContext.Users.FirstOrDefault(x => x.UserName == login);

        if (userEntity == null)
        {
            return new AuthenticatedUser("Неверный логин или пароль");
        }

        if (!_passwordService.Verify(userEntity.Password, plainTextPassword))
        {
            // Пароли, созданные до перехода на PasswordHasher, хранятся как SHA-256.
            // При успешном входе сразу перехэшируем их в актуальный формат.
            if (_passwordService.VerifyLegacySha256(userEntity.Password, plainTextPassword))
            {
                userEntity.Password = _passwordService.Hash(plainTextPassword);
                _applicationContext.SaveChanges();
            }
            else
            {
                return new AuthenticatedUser("Неверный логин или пароль");
            }
        }

        // Преобразуем Entity в DTO (Mapster)
        var userDto = userEntity.Adapt<UserDto>();

        var authenticatedUser = new AuthenticatedUser(userDto);
        authenticatedUser.SetJwtToken(GetJwtToken(userDto));
        authenticatedUser.SetRefreshToken(CreateRefreshToken(userDto));

        return authenticatedUser;
    }

    public AuthenticatedUser GetAuthenticatedUserByRefreshToken(string refreshToken)
    {
        var token = _applicationContext.RefreshToken.Include(u => u.User).FirstOrDefault(t => t.Token == refreshToken);
        if (token is null || token.TokenExpiryDate < DateTime.UtcNow)
        {
            return new AuthenticatedUser("Недействительный токен");
        }
        var user = _applicationContext.Users.FirstOrDefault(x => x.Id == token.User.Id).Adapt<UserDto>();
        if (user == null)
        {
            return new AuthenticatedUser("Недействительный токен");
        }
        var authenticatedUser = new AuthenticatedUser(user);
        authenticatedUser.SetJwtToken(GetJwtToken(user));
        authenticatedUser.SetRefreshToken(CreateRefreshToken(user));
        return authenticatedUser;
    }
    private JwtSecurityToken GetJwtToken(UserDto user)
    {
        AuthOptions authOptions = new(_configuration);
        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecurityKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(15)),
            signingCredentials: creds);

        return jwt;
    }

    private RefreshTokenEntity CreateRefreshToken(UserDto user)
    {
        var token = new RefreshTokenEntity
        {
            TokenExpiryDate = DateTime.UtcNow.AddDays(30),
            User = user.Adapt<UserEntity>(),
            Token = Guid.NewGuid().ToString()
        };
        SaveTokenToDatabase(token);
        return token;
    }
    private void SaveTokenToDatabase(RefreshTokenEntity token)
    {
        var tokenDatabase = _applicationContext.RefreshToken.FirstOrDefault(t => t.User == token.User);
        if (tokenDatabase is null)
        {
            _applicationContext.RefreshToken.Add(token);
            _applicationContext.SaveChanges();
        }
        else
        {
            tokenDatabase.Token = token.Token;
            tokenDatabase.TokenExpiryDate = token.TokenExpiryDate;
            _applicationContext.SaveChanges();
        }
    }
}

