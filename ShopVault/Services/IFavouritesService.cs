using ShopVault.Models;

namespace ShopVault.Services
{
    public interface IFavouritesService
    {
        Task<List<FavouriteItem>> GetFavouritesAsync();
        Task AddFavouriteAsync(Product product);
        Task RemoveFavouriteAsync(int productId);
        Task<bool> IsFavouriteAsync(int productId);
    }
}
