namespace ECommerceAPI.Common.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Count { get; set; }
        public int CategoryId { get; set; }
    }
}
