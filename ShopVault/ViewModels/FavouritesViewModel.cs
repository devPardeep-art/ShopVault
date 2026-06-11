using System.Collections.ObjectModel;
using ShopVault.Models;
using ShopVault.Services;

namespace ShopVault.ViewModels
{
    public class FavouritesViewModel : BaseViewModel
    {
        private readonly IFavouritesService _favouritesService;
        public ObservableCollection<FavouriteItem> Favourites { get; } = new();

        private bool _isEmpty;
        public bool IsEmpty { get => _isEmpty; set => SetProperty(ref _isEmpty, value); }

        public RelayCommand<FavouriteItem> RemoveCommand { get; }

        public FavouritesViewModel(IFavouritesService favouritesService)
        {
            _favouritesService = favouritesService;
            Title = "Favourites";
            RemoveCommand = new RelayCommand<FavouriteItem>(async item =>
            {
                if (item is null) return;
                await _favouritesService.RemoveFavouriteAsync(item.ProductId);
                Favourites.Remove(item);
                IsEmpty = Favourites.Count == 0;
            });
        }

        public async Task LoadAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var items = await _favouritesService.GetFavouritesAsync();
                Favourites.Clear();
                foreach (var item in items) Favourites.Add(item);
                IsEmpty = Favourites.Count == 0;
            }
            finally { IsBusy = false; }
        }
    }
}
