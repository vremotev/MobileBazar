using System.Security.Cryptography;
using System.Text;
using MobileBazar.Database;
using MobileBazar.Models;

namespace MobileBazar.Services;

public class AuthService : IAuthService
{
    private const string SessionUserIdKey = "auth_user_id";
    private readonly AppDatabase _database;

    public User? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser is not null;

    public AuthService(AppDatabase database)
    {
        _database = database;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(string fullName, string email, string phone, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Please fill in all required fields.");

        if (password.Length < 6)
            return (false, "Password must be at least 6 characters.");

        var existing = await _database.GetUserByEmailAsync(email);
        if (existing is not null)
            return (false, "An account with this email already exists.");

        var user = new User
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PhoneNumber = phone.Trim(),
            PasswordHash = HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        await _database.InsertUserAsync(user);
        CurrentUser = user;
        Preferences.Default.Set(SessionUserIdKey, user.Id);
        return (true, "Account created successfully.");
    }

    public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter both email and password.");

        var user = await _database.GetUserByEmailAsync(email);
        if (user is null || user.PasswordHash != HashPassword(password))
            return (false, "Invalid email or password.");

        CurrentUser = user;
        Preferences.Default.Set(SessionUserIdKey, user.Id);
        return (true, "Login successful.");
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(string email, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            return (false, "Please enter your email and a new password.");

        if (newPassword.Length < 6)
            return (false, "Password must be at least 6 characters.");

        var user = await _database.GetUserByEmailAsync(email);
        if (user is null)
            return (false, "No account found with that email address.");

        user.PasswordHash = HashPassword(newPassword);
        await _database.UpdateUserAsync(user);
        return (true, "Password updated successfully. You can now sign in.");
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(string fullName, string phone, string address)
    {
        if (CurrentUser is null)
            return (false, "No active user session.");

        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Full name cannot be empty.");

        CurrentUser.FullName = fullName.Trim();
        CurrentUser.PhoneNumber = phone.Trim();
        CurrentUser.Address = address.Trim();

        await _database.UpdateUserAsync(CurrentUser);
        return (true, "Profile updated successfully.");
    }

    public async Task<bool> TryRestoreSessionAsync()
    {
        var userId = Preferences.Default.Get(SessionUserIdKey, 0);
        if (userId <= 0)
            return false;

        var user = await _database.GetUserByIdAsync(userId);
        if (user is null)
        {
            Preferences.Default.Remove(SessionUserIdKey);
            return false;
        }

        CurrentUser = user;
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
        Preferences.Default.Remove(SessionUserIdKey);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
