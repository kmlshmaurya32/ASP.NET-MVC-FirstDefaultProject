using System.Security.Cryptography;
using System.Text;
using ASP_NET_MVC_FirstDefaultProject.Models;

namespace ASP_NET_MVC_FirstDefaultProject.Services;

public sealed class InMemoryUserService : IUserService
{
    private readonly List<User> _users = [];

    public bool EmailExists(string email)
    {
        return _users.Any(x => x.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public User? ValidateCredentials(string email, string password)
    {
        var normalized = email.Trim();
        var hashed = HashPassword(password);

        return _users.FirstOrDefault(x =>
            x.Email.Equals(normalized, StringComparison.OrdinalIgnoreCase)
            && x.PasswordHash == hashed);
    }

    public User CreateUser(string name, string email, string password)
    {
        var user = new User
        {
            Name = name.Trim(),
            Email = email.Trim(),
            PasswordHash = HashPassword(password)
        };

        _users.Add(user);
        return user;
    }

    private static string HashPassword(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
