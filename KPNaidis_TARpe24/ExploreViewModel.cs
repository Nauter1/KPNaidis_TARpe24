using System.Collections.ObjectModel;
using System.Windows.Input;

namespace KPNaidis_TARpe24
{
    public class ExploreViewModel : BaseViewModel
    {
        private readonly DatabaseService database;

        public ObservableCollection<Place> Places { get; set; }
        public ObservableCollection<Category> Categories { get; set; }

        public ICommand SelectCategoryCommand { get; }
        public ICommand AddFavoriteCommand { get; }
        public ICommand ShowDetailsCommand { get; }

        public ExploreViewModel(DatabaseService database)
        {
            this.database = database;

            Places = new ObservableCollection<Place>();

            Categories = new ObservableCollection<Category>
            {
                new() { Emoji="🏰", Title="Ajalugu", CategoryKey="history" },
                new() { Emoji="🌳", Title="Pargid", CategoryKey="parks" },
                new() { Emoji="🍽️", Title="Toit", CategoryKey="food" }
            };

            SelectCategoryCommand = new Command<string>(async (c) => await LoadCategory(c));

            AddFavoriteCommand = new Command<Place>(async (place) =>
            {
                await database.SaveFavoriteAsync(place);
            });

            ShowDetailsCommand = new Command<Place>((place) =>
            {
                // siia saad lisada Navigation.PushAsync(new DetailsPage(place));
            });

            _ = LoadCategory("history");
        }

        private async Task LoadCategory(string category)
        {
            Places.Clear();

            var items = await database.GetPlacesByCategoryAsync(category);

            foreach (var place in items)
                Places.Add(place);
        }
    }
}
