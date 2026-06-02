using System.Collections.ObjectModel;
using System.Windows.Input;

namespace KPNaidis_TARpe24
{
    public class FavoritesViewModel : BaseViewModel
    {
        private readonly DatabaseService database;

        public ObservableCollection<Place> Favorites { get; set; }

        public ICommand DeleteCommand { get; }

        public FavoritesViewModel(DatabaseService database)
        {
            this.database = database;

            Favorites = new ObservableCollection<Place>();

            DeleteCommand = new Command<Place>(async (place) =>
            {
                await database.DeleteFavoriteAsync(place);
                Favorites.Remove(place);
            });
        }

        public async Task LoadFavorites()
        {
            Favorites.Clear();

            var items = await database.GetFavoritesAsync();

            foreach (var item in items)
                Favorites.Add(item);
        }
    }
}
