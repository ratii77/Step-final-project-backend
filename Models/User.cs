using RATI_SHOP.Enums;

namespace RATI_SHOP.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public string? VerificationCode { get; set; }
    public bool IsVerified { get; set; } = false;
    public string? Avatar { get; set; }

    public List<CartItem> Items { get; set; } = new List<CartItem>();
    public List<Review> Reviews { get; set; } = new List<Review>();
}