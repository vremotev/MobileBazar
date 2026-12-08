using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class WishlistViewModel : BaseViewModel
{
    private readonly IWishlistService _wishlistService;

    public ObservableCollection<MobilePhone> WishlistMobiles { get; } = new();

    public WishlistViewModel(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
        Title = "Wishlist";
        _wishlistService.WishlistChanged += async (_, _) => await LoadWishlistAsync();
    }

    public async Task LoadWishlistAsync()
    {
        IsBusy = true;
        try
        {
            var items = await _wishlistService.GetWishlistMobilesAsync();
            WishlistMobiles.Clear();
            foreach (var item in items)
                WishlistMobiles.Add(item);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenDetailsAsync(MobilePhone mobile)
    {
        if (mobile is null) return;
        await Shell.Current.GoToAsync($"MobileDetailsPage?MobileId={mobile.MobileId}");
    }

    [RelayCommand]
    private async Task RemoveFromWishlistAsync(MobilePhone mobile)
    {
        if (mobile is null) return;
        await _wishlistService.RemoveFromWishlistAsync(mobile.MobileId);
    }

    [RelayCommand]
    private async Task BrowseMobilesAsync()
    {
        await Shell.Current.GoToAsync("//MainTabs/MobileListingPage");
    }
}
