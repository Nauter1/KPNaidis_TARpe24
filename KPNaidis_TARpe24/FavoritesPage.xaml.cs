namespace KPNaidis_TARpe24;

public partial class FavoritesPage : ContentPage
{
    public FavoritesPage()
    {
        InitializeComponent();
        BindingContext = new FavoritesViewModel(App.Database);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await (BindingContext as FavoritesViewModel).LoadFavorites();
    }
}
