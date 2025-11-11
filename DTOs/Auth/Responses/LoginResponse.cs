namespace RATI_SHOP.DTOs.Auth.Responses;

public class LoginResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}