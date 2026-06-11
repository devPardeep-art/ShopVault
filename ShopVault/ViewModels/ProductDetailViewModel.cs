using ShopVault.Models;
using ShopVault.Services;

namespace ShopVault.ViewModels
{
    public class ProductDetailViewModel : BaseViewModel
    {
        private readonly IFavouritesService _favouritesService;

        private Product? _product;
        public Product? Product { get => _product; set => SetProperty(ref _product, value); }

        private bool _isFavourite;
        public bool IsFavourite
        {
            get => _isFavourite;
            set { SetProperty(ref _isFavourite, value); OnPropertyChanged(nameof(FavouriteIcon)); }
        }

        public string FavouriteIcon => IsFavourite ? "★" : "☆";
        public RelayCommand ToggleFavouriteCommand { get; }

        public ProductDetailViewModel(IFavouritesService favouritesService)
        {
            _favouritesService = favouritesService;
            ToggleFavouriteCommand = new RelayCommand(async () => await ToggleFavouriteAsync());
        }

        public async Task InitialiseAsync(Product product)
        {
            Product = product;
            Title = product.Title;
            IsFavourite = await _favouritesService.IsFavouriteAsync(product.Id);
        }

        private async Task ToggleFavouriteAsync()
        {
            if (Product is null) return;
            if (IsFavourite) await _favouritesService.RemoveFavouriteAsync(Product.Id);
            else await _favouritesService.AddFavouriteAsync(Product);
            IsFavourite = !IsFavourite;
        }
    }
}
