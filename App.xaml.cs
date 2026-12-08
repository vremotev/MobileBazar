using MobileBazar.Services;

namespace MobileBazar;

public partial class App : Application
{
    private readonly IAuthService _authService;

    public App(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var shell = new AppShell();
        _ = InitializeSessionAsync(shell);
        return new Window(shell);
    }

    private async Task InitializeSessionAsync(AppShell shell)
    {
        var restored = await _authService.TryRestoreSessionAsync();
        if (restored)
        {
            await shell.GoToAsync("//MainTabs/HomePage");
        }
    }
}
