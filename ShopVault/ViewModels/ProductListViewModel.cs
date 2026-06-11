using System.Collections.ObjectModel;
using ShopVault.Models;
using ShopVault.Services;

namespace ShopVault.ViewModels
{
    public class ProductListViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private List<Product> _allProducts = new();

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<string> Categories { get; } = new();

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { if (SetProperty(ref _searchText, value)) ApplyFilters(); }
        }

        private string _selectedCategory = "All";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set { if (SetProperty(ref _selectedCategory, value)) ApplyFilters(); }
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand<Product> SelectProductCommand { get; }
        public event Action<Product>? ProductSelected;

        public ProductListViewModel(IProductService productService)
        {
            _productService = productService;
            Title = "ShopVault";
            RefreshCommand = new RelayCommand(async () => await LoadAsync());
            SelectProductCommand = new RelayCommand<Product>(p => { if (p is not null) ProductSelected?.Invoke(p); });
        }

        public async Task LoadAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                HasError = false;
                var products = await _productService.GetAllProductsAsync();
                var categories = await _productService.GetCategoriesAsync();
                _allProducts = products;
                Categories.Clear();
                Categories.Add("All");
                foreach (var cat in categories) Categories.Add(cat);
                ApplyFilters();
            }
            catch { HasError = true; }
            finally { IsBusy = false; }
        }

        private void ApplyFilters()
        {
            var filtered = _allProducts.AsEnumerable();
            if (SelectedCategory != "All")
                filtered = filtered.Where(p => p.Category == SelectedCategory);
            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(p =>
                    p.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            Products.Clear();
            foreach (var p in filtered) Products.Add(p);
        }
    }
}
