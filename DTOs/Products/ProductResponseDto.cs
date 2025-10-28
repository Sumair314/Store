using MyStoreApi.DTOs.Categories;

namespace MyStoreApi.DTOs.Products
{
    // ✅ Used when returning data to the client
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        // Include only essential category info
        public CategorySimpleDto? Category { get; set; }
    }
}
