using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        Title = "Sign In";
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy) return;
        ErrorMessage = string.Empty;
        IsBusy = true;

        try
        {
            var (success, message) = await _authService.LoginAsync(Email, Password);
            if (success)
            {
                if (_authService.CurrentUser?.Role == "Admin")
                    await Shell.Current.GoToAsync(nameof(Views.AdminDashboardPage));
                else
                    await Shell.Current.GoToAsync("//MainTabs/HomePage");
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
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }

    [RelayCommand]
    private async Task GoToForgotPasswordAsync()
    {
        await Shell.Current.GoToAsync("ForgotPasswordPage");
    }

    [RelayCommand]
    private async Task DemoCustomerLoginAsync()
    {
        Email = "customer@mobilebazar.com";
        Password = "Demo@123";
        await LoginAsync();
    }

    [RelayCommand]
    private async Task DemoAdminLoginAsync()
    {
        Email = "admin@mobilebazar.com";
        Password = "Admin@123";
        await LoginAsync();
    }

    [RelayCommand]
    private async Task ContinueAsGuestAsync()
    {
        await Shell.Current.GoToAsync("//MainTabs/HomePage");
    }
}
