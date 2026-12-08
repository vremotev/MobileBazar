using MobileBazar.ViewModels;

namespace MobileBazar.Views;

public partial class ComparePage : ContentPage
{
    private readonly CompareViewModel _viewModel;

    public ComparePage(CompareViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
