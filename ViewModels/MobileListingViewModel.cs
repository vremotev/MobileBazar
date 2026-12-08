using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

[QueryProperty(nameof(SelectedBrand), "Brand")]
[QueryProperty(nameof(SearchText), "Search")]
public partial class MobileListingViewModel : BaseViewModel
{
    private readonly IMobileService _mobileService;
    private List<MobilePhone> _allMobiles = new();

    [ObservableProperty]
    private string _selectedBrand = "All";

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedSort = "Featured";

    [ObservableProperty]
    private bool _only5G;

    public ObservableCollection<MobilePhone> Mobiles { get; } = new();
    public List<string> BrandFilters { get; } = new()
    {
        "All", "Apple", "Samsung", "OnePlus", "Xiaomi", "Vivo", "Oppo", "Realme", "Google Pixel"
    };

    public List<string> SortOptions { get; } = new()
    {
        "Featured", "Price: Low to High", "Price: High to Low", "Top Rated"
    };

    public MobileListingViewModel(IMobileService mobileService)
    {
        _mobileService = mobileService;
        Title = "Mobiles";
    }

    partial void OnSelectedBrandChanged(string value) => ApplyFilters();
    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedSortChanged(string value) => ApplyFilters();
    partial void OnOnly5GChanged(bool value) => ApplyFilters();

    public async Task LoadMobilesAsync()
    {
        if (_allMobiles.Count > 0)
        {
            ApplyFilters();
            return;
        }

        IsBusy = true;
        try
        {
            _allMobiles = await _mobileService.GetAllMobilesAsync();
            ApplyFilters();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SelectBrandFilter(string brand)
    {
        SelectedBrand = brand;
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SelectedBrand = "All";
        SearchText = string.Empty;
        SelectedSort = "Featured";
        Only5G = false;
    }

    private void ApplyFilters()
    {
        IEnumerable<MobilePhone> query = _allMobiles;

        if (!string.IsNullOrWhiteSpace(SelectedBrand) && !SelectedBrand.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(m => m.Brand.Equals(SelectedBrand, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(m =>
                m.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                m.Brand.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                m.Processor.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (Only5G)
        {
            query = query.Where(m => m.Supports5G);
        }

        query = SelectedSort switch
        {
            "Price: Low to High" => query.OrderBy(m => m.Price),
            "Price: High to Low" => query.OrderByDescending(m => m.Price),
            "Top Rated" => query.OrderByDescending(m => m.Rating),
            _ => query.OrderByDescending(m => m.IsTrending).ThenBy(m => m.MobileId)
        };

        Mobiles.Clear();
        foreach (var item in query)
            Mobiles.Add(item);
    }
}
