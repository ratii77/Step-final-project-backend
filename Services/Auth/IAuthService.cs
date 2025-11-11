using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Auth.Responses;
using RATI_SHOP.DTOs.Auth.Requests;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Auth;

public interface IAuthService
{
    Task<Result> Register(RegisterRequest req);
    Task<Result<LoginResponse>> Login(LoginRequest req);
    Task<Result<LoginResponse>> VerifyEmail(VerifyEmailRequest req);
    Task<Result<UserResponse>> GetUser(int userId);
}