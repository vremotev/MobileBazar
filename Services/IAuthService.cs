using MobileBazar.Models;

namespace MobileBazar.Services;

public interface IAuthService
{
    User? CurrentUser { get; }
    bool IsAuthenticated { get; }

    Task<(bool Success, string Message)> RegisterAsync(string fullName, string email, string phone, string password);
    Task<(bool Success, string Message)> LoginAsync(string email, string password);
    Task<(bool Success, string Message)> ResetPasswordAsync(string email, string newPassword);
    Task<(bool Success, string Message)> UpdateProfileAsync(string fullName, string phone, string address);
    Task<bool> TryRestoreSessionAsync();
    void Logout();
}
