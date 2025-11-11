namespace RATI_SHOP.DTOs.Auth.Requests;

public class VerifyEmailRequest
{
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}