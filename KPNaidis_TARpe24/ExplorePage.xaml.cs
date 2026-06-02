namespace KPNaidis_TARpe24;

public partial class ExplorePage : ContentPage
{
    public ExplorePage()
    {
        InitializeComponent();
        BindingContext = new ExploreViewModel(App.Database);
    }
}
