using System.Text.Json.Serialization;

namespace ShopVault.Models
{
    public class Product
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public double Price { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [JsonPropertyName("image")]
        public string ImageUrl { get; set; } = string.Empty;

        [JsonPropertyName("rating")]
        public ProductRating Rating { get; set; } = new();

        public string FormattedPrice => $"£{Price:F2}";
        public string CapitalisedCategory => Category.Length > 0
            ? char.ToUpper(Category[0]) + Category[1..]
            : Category;
    }

    public class ProductRating
    {
        [JsonPropertyName("rate")]
        public double Rate { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
