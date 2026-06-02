using SQLite;

namespace KPNaidis_TARpe24
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection database;

        public async Task Init()
        {
            if (database != null)
                return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "cityexplorer.db");

            database = new SQLiteAsyncConnection(path);
            await database.CreateTableAsync<Place>();

            // Lisa algandmed ainult siis, kui tabel on tühi
            if (await database.Table<Place>().CountAsync() == 0)
            {
                await database.InsertAsync(new Place
                {
                    Name = "Raekoja plats",
                    Description = "Tallinna vanalinna süda",
                    ImagePath = "raekojaplats.png",
                    Category = "history"
                });

                await database.InsertAsync(new Place
                {
                    Name = "Kadrioru park",
                    Description = "Tallinna kuulsaim park",
                    ImagePath = "kadriorg.png",
                    Category = "parks"
                });

                await database.InsertAsync(new Place
                {
                    Name = "McDonalds",
                    Description = "Tallinnas olev restoran",
                    ImagePath = "mcdonalds.png",
                    Category = "food"
                });
            }
        }

        public async Task<List<Place>> GetPlacesByCategoryAsync(string category)
        {
            await Init();
            return await database.Table<Place>()
                .Where(p => p.Category == category)
                .ToListAsync();
        }

        public async Task<List<Place>> GetFavoritesAsync()
        {
            await Init();
            return await database.Table<Place>()
                .Where(p => p.IsFavorite)
                .ToListAsync();
        }

        public async Task SaveFavoriteAsync(Place place)
        {
            await Init();
            place.IsFavorite = true;
            await database.UpdateAsync(place);
        }

        public async Task DeleteFavoriteAsync(Place place)
        {
            await Init();
            place.IsFavorite = false;
            await database.UpdateAsync(place);
        }
    }
}
