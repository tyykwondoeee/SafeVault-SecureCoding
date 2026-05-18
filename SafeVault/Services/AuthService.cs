using System;

public class AuthService
{
    private readonly Dictionary<string, User> _users = new();

    public bool Register(string username, string email, string password, string role = "user")
    {
        if (_users.ContainsKey(username))
            return false;

        var hashed = PasswordHasher.HashPassword(password);

        _users[username] = new User
        {
            Username = username,
            Email = email,
            PasswordHash = hashed,
            Role = role
        };

        return true;
    }

    public User? Login(string username, string password)
    {
        if (!_users.ContainsKey(username))
            return null;

        var user = _users[username];

        return PasswordHasher.VerifyPassword(password, user.PasswordHash)
            ? user
            : null;
    }
}
