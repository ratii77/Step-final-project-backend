namespace RATI_SHOP.DTOs.Auth.Requests;

public class RegisterRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
}