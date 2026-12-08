using MobileBazar.ViewModels;

namespace MobileBazar.Views;

public partial class MobileDetailsPage : ContentPage
{
    public MobileDetailsPage(MobileDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
