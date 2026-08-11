using Microsoft.EntityFrameworkCore;
using webapi.Model.Entities;

namespace webapi.Services;

public class DataSeeder
{
    private readonly DataContext _context;
    private readonly IConfiguration _configuration;

    public DataSeeder(DataContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task SeedAdminAsync()
    {
        // Проверяем, есть ли уже админ в БД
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
                Password = Password.Hash(adminPassword),
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                IsAdmin = true // Главный администратор
            };

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();

            Console.WriteLine("Администратор создан успешно!");
        }
    }
}
