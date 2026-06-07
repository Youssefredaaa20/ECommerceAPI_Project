namespace ECommerceAPI.Common.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
    }
}
