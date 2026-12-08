using MobileBazar.Models;

namespace MobileBazar.Services;

public interface IWishlistService
{
    event EventHandler? WishlistChanged;

    Task<List<MobilePhone>> GetWishlistMobilesAsync();
    Task<bool> IsInWishlistAsync(int mobileId);
    Task ToggleWishlistAsync(int mobileId);
    Task RemoveFromWishlistAsync(int mobileId);
}
