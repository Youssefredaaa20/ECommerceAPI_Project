namespace ECommerceAPI.Data.Entities
{
    public class Cart
    {
        public int Id { get; set; }

        // Foreign key
        public string UserId { get; set; } = null!;

        // Navigation properties
        public ApplicationUser User { get; set; } = null!;
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
