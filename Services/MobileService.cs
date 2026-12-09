using MobileBazar.Models;
using MobileBazar.Repository;

namespace MobileBazar.Services;

/// <summary>
/// Mobile catalog service. Currently backed by IMobileRepository (sample data),
/// structured for seamless replacement with a REST API HttpClient implementation.
/// </summary>
public class MobileService : IMobileService
{
    private readonly IMobileRepository _repository;

    public MobileService(IMobileRepository repository)
    {
        _repository = repository;
    }

    public Task<List<MobilePhone>> GetAllMobilesAsync() => _repository.GetAllMobilesAsync();
    public Task<MobilePhone?> GetMobileByIdAsync(int mobileId) => _repository.GetMobileByIdAsync(mobileId);
    public Task<List<MobilePhone>> GetMobilesByBrandAsync(string brand) => _repository.GetMobilesByBrandAsync(brand);
    public Task<List<MobilePhone>> GetTrendingMobilesAsync() => _repository.GetTrendingMobilesAsync();
    public Task<List<MobilePhone>> GetLatestMobilesAsync() => _repository.GetLatestMobilesAsync();
    public Task<List<BrandItem>> GetPopularBrandsAsync() => _repository.GetPopularBrandsAsync();
    public Task<List<BannerItem>> GetPromotionalBannersAsync() => _repository.GetPromotionalBannersAsync();
    public Task AddMobileAsync(MobilePhone mobile) => _repository.AddMobileAsync(mobile);
    public Task DeleteMobileAsync(int mobileId) => _repository.DeleteMobileAsync(mobileId);
}
