// Services/AuthService.cs
using Microsoft.AspNetCore.Identity;
using System.Collections.Concurrent;

public interface IAuthService
{
    AppUser? Authenticate(string username, string password);
}

public class AuthService : IAuthService
{
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly ConcurrentDictionary<string, AppUser> _users;

    public AuthService(IPasswordHasher<AppUser> hasher)
    {
        _hasher = hasher;
        _users = new ConcurrentDictionary<string, AppUser>();

        // Seed: one admin, one regular user
        var admin = new AppUser { Id = 1, Username = "admin", Role = "admin" };
        admin.PasswordHash = _hasher.HashPassword(admin, "AdminPass123!");
        _users.TryAdd(admin.Username, admin);

        var user = new AppUser { Id = 2, Username = "alice", Role = "user" };
        user.PasswordHash = _hasher.HashPassword(user, "UserPass456!");
        _users.TryAdd(user.Username, user);
    }

    public AppUser? Authenticate(string username, string password)
    {
        if (!_users.TryGetValue(username, out var u))
            return null;

        var result = _hasher.VerifyHashedPassword(u, u.PasswordHash, password);
        return result == PasswordVerificationResult.Success ? u : null;
    }
}
