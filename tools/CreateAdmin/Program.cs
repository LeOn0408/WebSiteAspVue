using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using webapi.Model.Entities;
using webapi.Services;

// Утилита создания/сброса пароля администратора.
// Заменяет прежний автоматический сидинг (DataSeeder), который при каждом старте
// приложения создавал "admin" с паролем из конфигурации. Теперь пароль не хранится
// в appsettings, а передаётся через --password/ADMIN_PASSWORD или вводится интерактивно.

Console.OutputEncoding = System.Text.Encoding.UTF8;

var cliArgs = Environment.GetCommandLineArgs().Skip(1).ToArray();

string? connection = null;
string username = "admin";
string? email = null;
string? password = null;
bool reset = false;

for (int i = 0; i < cliArgs.Length; i++)
{
    var a = cliArgs[i];
    switch (a)
    {
        case "-h":
        case "--help":
            PrintHelp();
            return 0;
        case "-c":
        case "--connection":
            if (i + 1 >= cliArgs.Length) { Console.Error.WriteLine("Отсутствует значение для " + a); return 2; }
            connection = cliArgs[++i];
            break;
        case "-u":
        case "--username":
            if (i + 1 >= cliArgs.Length) { Console.Error.WriteLine("Отсутствует значение для " + a); return 2; }
            username = cliArgs[++i];
            break;
        case "-e":
        case "--email":
            if (i + 1 >= cliArgs.Length) { Console.Error.WriteLine("Отсутствует значение для " + a); return 2; }
            email = cliArgs[++i];
            break;
        case "-p":
        case "--password":
            if (i + 1 >= cliArgs.Length) { Console.Error.WriteLine("Отсутствует значение для " + a); return 2; }
            password = cliArgs[++i];
            break;
        case "--reset":
            reset = true;
            break;
        default:
            Console.Error.WriteLine("Неизвестный параметр: " + a);
            PrintHelp();
            return 2;
    }
}

connection ??= Environment.GetEnvironmentVariable("ADMIN_CONNECTION")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

if (string.IsNullOrWhiteSpace(connection))
{
    Console.Error.WriteLine("Не задана строка подключения. Используйте --connection или переменную окружения ADMIN_CONNECTION.");
    return 2;
}

email ??= "admin@example.com";

password ??= Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

if (string.IsNullOrEmpty(password))
{
    password = ReadPassword("Введите пароль администратора: ");
}

if (string.IsNullOrEmpty(password))
{
    Console.Error.WriteLine("Пароль не задан.");
    return 2;
}

if (password.Length < 8)
{
    Console.Error.WriteLine("Предупреждение: длина пароля меньше 8 символов.");
}

try
{
    var serverVersion = ServerVersion.AutoDetect(connection);
    var options = new DbContextOptionsBuilder<DataContext>()
        .UseMySql(connection, serverVersion)
        .Options;

    await using var context = new DataContext(options, new ConfigurationBuilder().Build());

    var hasher = new SecurePasswordService();
    var existing = await context.Users.FirstOrDefaultAsync(u => u.UserName == username);

    if (existing is not null && !reset)
    {
        Console.WriteLine($"Пользователь \"{username}\" уже существует. Для смены пароля запустите с ключом --reset.");
        return 0;
    }

    if (existing is null)
    {
        existing = new UserEntity
        {
            UserName = username,
            Email = email,
            FirstName = "Admin",
            LastName = "User",
            IsAdmin = true,
        };
        context.Users.Add(existing);
        Console.WriteLine($"Создание администратора \"{username}\"...");
    }
    else
    {
        existing.Email = email;
        Console.WriteLine($"Смена пароля администратора \"{username}\"...");
    }

    existing.Password = hasher.Hash(password);
    await context.SaveChangesAsync();

    Console.WriteLine("Готово.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine("Ошибка: " + ex.Message);
    return 1;
}

static string? ReadPassword(string prompt)
{
    Console.Write(prompt);
    if (Console.IsInputRedirected)
    {
        return Console.ReadLine();
    }

    var sb = new System.Text.StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (sb.Length > 0) sb.Length--;
        }
        else if (!char.IsControl(key.KeyChar))
        {
            sb.Append(key.KeyChar);
        }
    }

    return sb.ToString();
}

static void PrintHelp()
{
    Console.WriteLine(
        "Создание / сброс пароля администратора (вместо автоматического сидинга).\n" +
        "\n" +
        "Использование: CreateAdmin [параметры]\n" +
        "  -c, --connection <строка>   Строка подключения MySQL\n" +
        "  -u, --username <имя>        Логин (по умолчанию: admin)\n" +
        "  -e, --email <email>         Email (по умолчанию: admin@example.com)\n" +
        "  -p, --password <пароль>     Пароль (НЕ рекомендуется — остаётся в истории shell)\n" +
        "      --reset                 Сбросить пароль, если пользователь уже существует\n" +
        "  -h, --help                  Справка\n" +
        "\n" +
        "Переменные окружения:\n" +
        "  ADMIN_CONNECTION            Строка подключения (если не задан --connection)\n" +
        "  ADMIN_PASSWORD              Пароль (если не задан --password и нет интерактивного ввода)\n" +
        "\n" +
        "Примеры:\n" +
        "  CreateAdmin --connection \"server=localhost;user=root;password=...;database=aparshukov\"\n" +
        "  ADMIN_PASSWORD=... CreateAdmin --reset -u admin -e admin@example.com -c \"...\"");
}
