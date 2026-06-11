using System.Net.Http.Json;
using ShopVault.Models;

namespace ShopVault.Services
{
    // Fetches products from the FakeStore API with simple in-memory caching
    public class ProductService : IProductService
    {
        private readonly HttpClient _http;
        private List<Product>? _cachedProducts;
        private List<string>? _cachedCategories;
        private const string BaseUrl = "https://fakestoreapi.com";

        public ProductService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri(BaseUrl);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            if (_cachedProducts is not null)
                return _cachedProducts;

            var products = await _http.GetFromJsonAsync<List<Product>>("/products");
            _cachedProducts = products ?? new List<Product>();
            return _cachedProducts;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            if (_cachedCategories is not null)
                return _cachedCategories;

            var categories = await _http.GetFromJsonAsync<List<string>>("/products/categories");
            _cachedCategories = categories ?? new List<string>();
            return _cachedCategories;
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            if (_cachedProducts is not null)
                return _cachedProducts.Where(p => p.Category == category).ToList();

            var products = await _http.GetFromJsonAsync<List<Product>>($"/products/category/{category}");
            return products ?? new List<Product>();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            if (_cachedProducts is not null)
                return _cachedProducts.FirstOrDefault(p => p.Id == id);

            return await _http.GetFromJsonAsync<Product>($"/products/{id}");
        }
    }
}
