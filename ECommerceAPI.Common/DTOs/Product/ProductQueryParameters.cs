namespace ECommerceAPI.Common.DTOs.Product
{
    public class ProductQueryParameters
    {
        public int? CategoryId { get; set; }
        public string? Name { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
