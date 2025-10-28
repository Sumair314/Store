using MyStoreApi.DTOs.Products

namespace MyStoreApi.DTOs.Categories
{
    // ✅ Used when returning a category with its products
    public class CategoryResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Include minimal product info
        public List<ProductSimpleDto> Products { get; set; } = new();
    }
}
