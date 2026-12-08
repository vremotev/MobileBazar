using MobileBazar.ViewModels;

namespace MobileBazar.Views;

public partial class MobileListingPage : ContentPage
{
    private readonly MobileListingViewModel _viewModel;

    public MobileListingPage(MobileListingViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadMobilesAsync();
    }
}
