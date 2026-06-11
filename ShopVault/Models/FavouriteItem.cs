namespace ShopVault.Models
{
    public class FavouriteItem
    {
        public int ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;

        public string FormattedPrice => $"£{Price:F2}";

        public static FavouriteItem FromProduct(Product p) => new()
        {
            ProductId = p.Id,
            Title = p.Title,
            ImageUrl = p.ImageUrl,
            Price = p.Price,
            Category = p.Category
        };
    }
}
