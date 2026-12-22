using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using webapi.Model.DTO;
using webapi.Model.Entities;

namespace webapi.Services.User;

public class UserService : IUserService
{
    private readonly IConfiguration _configuration;
    private readonly DataContext _applicationContext;
    private readonly SecurePasswordService _passwordService;

    public UserService(
        IConfiguration configuration,
        DataContext applicationContext,
        SecurePasswordService passwordService)
    {
        _configuration = configuration;
        _applicationContext = applicationContext;
        _passwordService = passwordService;
    }

    public int Add(UserDto dto)
    {
        throw new NotImplementedException();
    }

    public bool Delete(UserDto dto)
    {
        throw new NotImplementedException();
    }

    public UserDto Get(int id)
    {
        UserEntity userEntity = _applicationContext.Users.FirstOrDefault(u => u.Id == id) ?? throw new InvalidOperationException();
        UserDto user = userEntity.Adapt<UserDto>();
        return user;
    }

    public IEnumerable<UserDto> GetAll()
    {
        throw new NotImplementedException();
    }

    public bool Update(UserDto dto)
    {
        throw new NotImplementedException();
    }

    public async Task<(bool IsSuccess, string ErrorMessage)> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _applicationContext.Users.FindAsync(userId);
        if (user == null)
        {
            return (false, "Пользователь не найден");
        }

        var isCurrentPasswordValid = _passwordService.Verify(user.Password, currentPassword) ||
            _passwordService.VerifyLegacySha256(user.Password, currentPassword);

        if (!isCurrentPasswordValid)
        {
            return (false, "Неверный текущий пароль");
        }

        user.Password = _passwordService.Hash(newPassword);
        await _applicationContext.SaveChangesAsync();

        return (true, "Пароль успешно изменен");
    }

}
