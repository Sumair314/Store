namespace MyStoreApi.DTOs.Products
{
    // ✅ Lightweight version for embedding in CategoryResponseDto
    public class ProductSimpleDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
