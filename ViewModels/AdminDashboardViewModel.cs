using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class AdminDashboardViewModel : BaseViewModel
{
    private readonly IMobileService _mobileService;
    private readonly IAuthService _authService;

    [ObservableProperty]
    private int _totalMobiles;

    [ObservableProperty]
    private int _totalBrands = 8;

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private string _newBrand = "Apple";

    [ObservableProperty]
    private string _newPrice = string.Empty;

    [ObservableProperty]
    private string _newRam = "8 GB";

    [ObservableProperty]
    private string _newStorage = "256 GB";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<MobilePhone> Mobiles { get; } = new();
    public List<string> Brands { get; } = new()
    {
        "Apple", "Samsung", "OnePlus", "Xiaomi", "Vivo", "Oppo", "Realme", "Google Pixel"
    };

    public AdminDashboardViewModel(IMobileService mobileService, IAuthService authService)
    {
        _mobileService = mobileService;
        _authService = authService;
        Title = "Admin Dashboard";
    }

    public async Task LoadMobilesAsync()
    {
        IsBusy = true;
        try
        {
            var list = await _mobileService.GetAllMobilesAsync();
            Mobiles.Clear();
            foreach (var m in list)
                Mobiles.Add(m);
            TotalMobiles = Mobiles.Count;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddMobileAsync()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(NewName) || !decimal.TryParse(NewPrice, out var price) || price <= 0)
        {
            ErrorMessage = "Enter a valid smartphone name and price.";
            return;
        }

        var mobile = new MobilePhone
        {
            Name = NewName.Trim(),
            Brand = NewBrand,
            Price = price,
            OriginalPrice = price + 50,
            DiscountPercent = 5,
            Ram = NewRam.Trim(),
            Storage = NewStorage.Trim(),
            Rating = 4.7,
            ReviewCount = 1,
            ImageUrl = "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16.jpg",
            GalleryImages = new() { "https://fdn2.gsmarena.com/vv/bigpic/apple-iphone-16.jpg" },
            DisplaySize = "6.7-inch",
            DisplayResolution = "120Hz AMOLED",
            Processor = "Flagship Processor",
            BatteryCapacity = "5000 mAh",
            RearCamera = "50 MP Triple Camera",
            FrontCamera = "16 MP",
            OperatingSystem = "Android 15",
            Supports5G = true,
            AvailableColors = new() { "Midnight Black", "Silver" },
            IsLatest = true,
            Description = $"Added by Admin ({NewBrand} {NewName.Trim()})."
        };

        await _mobileService.AddMobileAsync(mobile);
        NewName = string.Empty;
        NewPrice = string.Empty;
        StatusMessage = $"{mobile.Name} added to catalog.";
        await LoadMobilesAsync();
    }

    [RelayCommand]
    private async Task DeleteMobileAsync(MobilePhone mobile)
    {
        if (mobile is null) return;
        await _mobileService.DeleteMobileAsync(mobile.MobileId);
        StatusMessage = $"{mobile.Name} removed.";
        await LoadMobilesAsync();
    }

    [RelayCommand]
    private async Task ViewStorefrontAsync()
    {
        await Shell.Current.GoToAsync("//MainTabs/HomePage");
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
