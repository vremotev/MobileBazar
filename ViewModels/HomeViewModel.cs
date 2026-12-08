using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IMobileService _mobileService;
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _welcomeText = "Welcome to Mobile Bazar";

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    public ObservableCollection<BannerItem> Banners { get; } = new();
    public ObservableCollection<BrandItem> Brands { get; } = new();
    public ObservableCollection<MobilePhone> TrendingMobiles { get; } = new();
    public ObservableCollection<MobilePhone> LatestMobiles { get; } = new();

    public HomeViewModel(IMobileService mobileService, IAuthService authService)
    {
        _mobileService = mobileService;
        _authService = authService;
        Title = "Home";
    }

    public async Task LoadDataAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            if (_authService.CurrentUser is not null)
                WelcomeText = $"Hello, {_authService.CurrentUser.FullName.Split(' ')[0]}";

            var bannersTask = _mobileService.GetPromotionalBannersAsync();
            var brandsTask = _mobileService.GetPopularBrandsAsync();
            var trendingTask = _mobileService.GetTrendingMobilesAsync();
            var latestTask = _mobileService.GetLatestMobilesAsync();

            await Task.WhenAll(bannersTask, brandsTask, trendingTask, latestTask);

            Banners.Clear();
            foreach (var b in await bannersTask) Banners.Add(b);

            Brands.Clear();
            foreach (var br in await brandsTask) Brands.Add(br);

            TrendingMobiles.Clear();
            foreach (var m in await trendingTask) TrendingMobiles.Add(m);

            LatestMobiles.Clear();
            foreach (var m in await latestTask) LatestMobiles.Add(m);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        var query = Uri.EscapeDataString(SearchQuery.Trim());
        await Shell.Current.GoToAsync($"//MainTabs/MobileListingPage?Search={query}");
    }

    [RelayCommand]
    private async Task SelectBrandAsync(BrandItem brand)
    {
        if (brand is null) return;
        var encoded = Uri.EscapeDataString(brand.Name);
        await Shell.Current.GoToAsync($"//MainTabs/MobileListingPage?Brand={encoded}");
    }

    [RelayCommand]
    private async Task SelectBannerAsync(BannerItem banner)
    {
        if (banner is null || string.IsNullOrWhiteSpace(banner.TargetBrand)) return;
        var encoded = Uri.EscapeDataString(banner.TargetBrand);
        await Shell.Current.GoToAsync($"//MainTabs/MobileListingPage?Brand={encoded}");
    }

    [RelayCommand]
    private async Task ViewAllMobilesAsync()
    {
        await Shell.Current.GoToAsync("//MainTabs/MobileListingPage");
    }
}
