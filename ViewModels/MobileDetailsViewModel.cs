using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

[QueryProperty(nameof(MobileId), "MobileId")]
public partial class MobileDetailsViewModel : BaseViewModel
{
    private readonly IMobileService _mobileService;
    private readonly IWishlistService _wishlistService;
    private readonly ICompareService _compareService;

    [ObservableProperty]
    private int _mobileId;

    [ObservableProperty]
    private MobilePhone? _mobile;

    [ObservableProperty]
    private bool _isInWishlist;

    [ObservableProperty]
    private bool _isInCompare;

    [ObservableProperty]
    private string _wishlistButtonText = "Add to Wishlist";

    [ObservableProperty]
    private string _compareButtonText = "Compare";

    [ObservableProperty]
    private string _actionFeedback = string.Empty;

    public MobileDetailsViewModel(
        IMobileService mobileService,
        IWishlistService wishlistService,
        ICompareService compareService)
    {
        _mobileService = mobileService;
        _wishlistService = wishlistService;
        _compareService = compareService;
        Title = "Specifications";
    }

    partial void OnMobileIdChanged(int value)
    {
        _ = LoadMobileAsync(value);
    }

    public async Task LoadMobileAsync(int id)
    {
        if (id <= 0) return;
        IsBusy = true;
        ActionFeedback = string.Empty;

        try
        {
            Mobile = await _mobileService.GetMobileByIdAsync(id);
            if (Mobile is not null)
            {
                Title = Mobile.Name;
                IsInWishlist = await _wishlistService.IsInWishlistAsync(id);
                IsInCompare = _compareService.IsSelected(id);
                UpdateButtonLabels();
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleWishlistAsync()
    {
        if (Mobile is null) return;
        await _wishlistService.ToggleWishlistAsync(Mobile.MobileId);
        IsInWishlist = await _wishlistService.IsInWishlistAsync(Mobile.MobileId);
        UpdateButtonLabels();
        ActionFeedback = IsInWishlist ? "Added to your Wishlist." : "Removed from your Wishlist.";
    }

    [RelayCommand]
    private void ToggleCompare()
    {
        if (Mobile is null) return;
        var (_, message) = _compareService.ToggleCompare(Mobile);
        IsInCompare = _compareService.IsSelected(Mobile.MobileId);
        UpdateButtonLabels();
        ActionFeedback = message;
    }

    private void UpdateButtonLabels()
    {
        WishlistButtonText = IsInWishlist ? "♥ In Wishlist" : "♡ Add to Wishlist";
        CompareButtonText = IsInCompare ? "✓ In Compare" : "+ Compare";
    }
}
