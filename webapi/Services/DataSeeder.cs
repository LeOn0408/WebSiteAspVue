using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using webapi.Model.Entities;

namespace webapi.Services;

public class DataSeeder
{
    private readonly DataContext _context;
    private readonly IConfiguration _configuration;
    // Добавляем встроенный безопасный хэшер паролей ASP.NET Core
    private readonly PasswordHasher<UserEntity> _passwordHasher;

    public DataSeeder(DataContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<UserEntity>();
    }

    public async Task SeedAdminAsync()
    {
        var adminExists = await _context.Users.AnyAsync(u => u.UserName == "admin");

        if (!adminExists)
        {
            var adminPassword = _configuration.GetSection("SecurityPass").Value;
            var adminEmail = _configuration.GetSection("AdminMail").Value ?? "admin@example.com";

            if (string.IsNullOrEmpty(adminPassword))
            {
                throw new Exception("SecurityPass не задан в конфигурации! Невозможно создать админа.");
            }

            var admin = new UserEntity
            {
                UserName = "admin",
                Password = _passwordHasher.HashPassword(null, adminPassword),
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                IsAdmin = true 
            };

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();

            Console.WriteLine("✅ Администратор создан успешно!");
        }
    }
}