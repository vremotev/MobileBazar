using MobileBazar.Database;
using MobileBazar.Repository;
using MobileBazar.Services;
using MobileBazar.ViewModels;
using MobileBazar.Views;

namespace MobileBazar;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        // Database & Repositories
        builder.Services.AddSingleton<AppDatabase>();
        builder.Services.AddSingleton<IMobileRepository, SampleMobileRepository>();

        // Services
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IMobileService, MobileService>();
        builder.Services.AddSingleton<IWishlistService, WishlistService>();
        builder.Services.AddSingleton<ICompareService, CompareService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<ForgotPasswordViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<MobileListingViewModel>();
        builder.Services.AddTransient<MobileDetailsViewModel>();
        builder.Services.AddTransient<WishlistViewModel>();
        builder.Services.AddTransient<CompareViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<AdminDashboardViewModel>();

        // Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<MobileListingPage>();
        builder.Services.AddTransient<MobileDetailsPage>();
        builder.Services.AddTransient<WishlistPage>();
        builder.Services.AddTransient<ComparePage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<AdminDashboardPage>();

        return builder.Build();
    }
}
