namespace MyStoreApi.DTOs.Categories
{
    // ✅ Used for POST requests
    public class CategoryCreateDto
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
