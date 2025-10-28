namespace MyStoreApi.DTOs.Categories
{
    // ✅ Lightweight version for embedding in ProductResponseDto
    public class CategorySimpleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
