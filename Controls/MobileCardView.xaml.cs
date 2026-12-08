using MobileBazar.Models;

namespace MobileBazar.Controls;

public partial class MobileCardView : ContentView
{
    public MobileCardView()
    {
        InitializeComponent();
    }

    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is MobilePhone mobile)
        {
            await Shell.Current.GoToAsync($"MobileDetailsPage?MobileId={mobile.MobileId}");
        }
    }
}
