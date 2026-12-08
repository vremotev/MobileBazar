using MobileBazar.Database;
using MobileBazar.Models;

namespace MobileBazar.Services;

public class WishlistService : IWishlistService
{
    private readonly AppDatabase _database;
    private readonly IAuthService _authService;
    private readonly IMobileService _mobileService;

    public event EventHandler? WishlistChanged;

    public WishlistService(AppDatabase database, IAuthService authService, IMobileService mobileService)
    {
        _database = database;
        _authService = authService;
        _mobileService = mobileService;
    }

    private int CurrentUserId => _authService.CurrentUser?.Id ?? 0;

    public async Task<List<MobilePhone>> GetWishlistMobilesAsync()
    {
        if (CurrentUserId <= 0)
            return new List<MobilePhone>();

        var items = await _database.GetWishlistItemsAsync(CurrentUserId);
        var allMobiles = await _mobileService.GetAllMobilesAsync();
        var mobileMap = allMobiles.ToDictionary(m => m.MobileId);

        var result = new List<MobilePhone>();
        foreach (var item in items)
        {
            if (mobileMap.TryGetValue(item.MobileId, out var mobile))
                result.Add(mobile);
        }
        return result;
    }

    public async Task<bool> IsInWishlistAsync(int mobileId)
    {
        if (CurrentUserId <= 0)
            return false;

        return await _database.IsInWishlistAsync(CurrentUserId, mobileId);
    }

    public async Task ToggleWishlistAsync(int mobileId)
    {
        if (CurrentUserId <= 0)
            return;

        if (await _database.IsInWishlistAsync(CurrentUserId, mobileId))
            await _database.RemoveFromWishlistAsync(CurrentUserId, mobileId);
        else
            await _database.AddToWishlistAsync(CurrentUserId, mobileId);

        WishlistChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task RemoveFromWishlistAsync(int mobileId)
    {
        if (CurrentUserId <= 0)
            return;

        await _database.RemoveFromWishlistAsync(CurrentUserId, mobileId);
        WishlistChanged?.Invoke(this, EventArgs.Empty);
    }
}
