using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _fullName = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    private string _address = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _userInitials = "MB";

    public ProfileViewModel(IAuthService authService)
    {
        _authService = authService;
        Title = "Profile";
    }

    public void LoadProfile()
    {
        StatusMessage = string.Empty;
        ErrorMessage = string.Empty;
        var user = _authService.CurrentUser;
        if (user is null) return;

        FullName = user.FullName;
        Email = user.Email;
        PhoneNumber = user.PhoneNumber;
        Address = user.Address;

        var parts = user.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        UserInitials = parts.Length >= 2
            ? $"{parts[0][0]}{parts[1][0]}".ToUpperInvariant()
            : user.FullName.Length > 0 ? user.FullName[0].ToString().ToUpperInvariant() : "MB";
    }

    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        if (IsBusy) return;
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        IsBusy = true;

        try
        {
            var (success, message) = await _authService.UpdateProfileAsync(FullName, PhoneNumber, Address);
            if (success)
            {
                StatusMessage = message;
                LoadProfile();
                StatusMessage = message;
            }
            else
            {
                ErrorMessage = message;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
