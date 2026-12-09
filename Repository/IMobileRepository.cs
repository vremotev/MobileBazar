using MobileBazar.Models;

namespace MobileBazar.Repository;

public interface IMobileRepository
{
    Task<List<MobilePhone>> GetAllMobilesAsync();
    Task<MobilePhone?> GetMobileByIdAsync(int mobileId);
    Task<List<MobilePhone>> GetMobilesByBrandAsync(string brand);
    Task<List<MobilePhone>> GetTrendingMobilesAsync();
    Task<List<MobilePhone>> GetLatestMobilesAsync();
    Task<List<BrandItem>> GetPopularBrandsAsync();
    Task<List<BannerItem>> GetPromotionalBannersAsync();
    Task AddMobileAsync(MobilePhone mobile);
    Task DeleteMobileAsync(int mobileId);
}
