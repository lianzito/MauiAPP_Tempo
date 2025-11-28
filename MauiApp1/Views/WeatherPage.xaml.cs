using MauiApp1.ViewModels;
namespace MauiApp1.Views;

public partial class WeatherPage : ContentPage
{
    private WeatherViewModel _vm;

    public WeatherPage(WeatherViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // O erro estava aqui: chamando um nome que não existia ou sem o await
        if (_vm != null)
        {
            await _vm.OnAppearingAsync();
        }
    }
}