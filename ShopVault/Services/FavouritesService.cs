using System.Text.Json;
using ShopVault.Models;

namespace ShopVault.Services
{
    // Stores favourites locally using MAUI Preferences serialised as JSON
    public class FavouritesService : IFavouritesService
    {
        private const string StorageKey = "shopvault_favourites";
        private List<FavouriteItem>? _cache;

        public async Task<List<FavouriteItem>> GetFavouritesAsync()
        {
            if (_cache is not null) return _cache;
            await Task.CompletedTask;
            var json = Preferences.Default.Get(StorageKey, string.Empty);
            _cache = string.IsNullOrEmpty(json)
                ? new List<FavouriteItem>()
                : JsonSerializer.Deserialize<List<FavouriteItem>>(json) ?? new List<FavouriteItem>();
            return _cache;
        }

        public async Task AddFavouriteAsync(Product product)
        {
            var favourites = await GetFavouritesAsync();
            if (favourites.Any(f => f.ProductId == product.Id)) return;
            favourites.Add(FavouriteItem.FromProduct(product));
            await PersistAsync(favourites);
        }

        public async Task RemoveFavouriteAsync(int productId)
        {
            var favourites = await GetFavouritesAsync();
            favourites.RemoveAll(f => f.ProductId == productId);
            await PersistAsync(favourites);
        }

        public async Task<bool> IsFavouriteAsync(int productId)
        {
            var favourites = await GetFavouritesAsync();
            return favourites.Any(f => f.ProductId == productId);
        }

        private async Task PersistAsync(List<FavouriteItem> favourites)
        {
            await Task.CompletedTask;
            Preferences.Default.Set(StorageKey, JsonSerializer.Serialize(favourites));
        }
    }
}
