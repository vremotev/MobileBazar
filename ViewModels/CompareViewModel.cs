using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MobileBazar.Models;
using MobileBazar.Services;

namespace MobileBazar.ViewModels;

public partial class CompareViewModel : BaseViewModel
{
    private readonly ICompareService _compareService;
    private readonly IMobileService _mobileService;

    [ObservableProperty]
    private bool _hasEnoughToCompare;

    [ObservableProperty]
    private MobilePhone? _selectedMobileToAdd;

    public ObservableCollection<MobilePhone> ComparedMobiles { get; } = new();
    public ObservableCollection<MobilePhone> AvailableMobiles { get; } = new();

    public CompareViewModel(ICompareService compareService, IMobileService mobileService)
    {
        _compareService = compareService;
        _mobileService = mobileService;
        Title = "Compare";
        _compareService.CompareListChanged += (_, _) => RefreshCompared();
    }

    public async Task LoadAsync()
    {
        if (AvailableMobiles.Count == 0)
        {
            var all = await _mobileService.GetAllMobilesAsync();
            foreach (var m in all)
                AvailableMobiles.Add(m);
        }
        RefreshCompared();
    }

    private void RefreshCompared()
    {
        ComparedMobiles.Clear();
        foreach (var m in _compareService.SelectedMobiles)
            ComparedMobiles.Add(m);

        HasEnoughToCompare = ComparedMobiles.Count >= 2;
    }

    [RelayCommand]
    private void AddSelectedMobile()
    {
        if (SelectedMobileToAdd is null) return;
        _compareService.ToggleCompare(SelectedMobileToAdd);
        SelectedMobileToAdd = null;
    }

    [RelayCommand]
    private void RemoveMobile(MobilePhone mobile)
    {
        if (mobile is null) return;
        _compareService.Remove(mobile.MobileId);
    }

    [RelayCommand]
    private void ClearAll()
    {
        _compareService.Clear();
    }
}
