using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Auth.Responses;
using RATI_SHOP.DTOs.Auth.Requests;
using RATI_SHOP.Data;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Auth;

public class AuthService : IAuthService
{
    private readonly DataContext _context;
    private readonly IConfiguration _config;
    private readonly SmtpService _smtpService;

    public AuthService(DataContext context, SmtpService smtpService, IConfiguration config)
    {
        _config = config;
        _context = context;
        _smtpService = smtpService;
    }


    public async Task<Result> Register(RegisterRequest req)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Email == req.Email);

        if (userExists) return Result.Failure(400, "Email already exists");

        var ran = new Random();
        var code = ran.Next(100_000, 999_999).ToString();

        User user = new User()
        {
            Email = req.Email,
            Username = req.Username,
            VerificationCode = code,
            Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        await _smtpService.SendEmail("Email verification", user.Email, $"Code: {code}");

        return Result.Success();
    }

    public async Task<Result<LoginResponse>> Login(LoginRequest req)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
        {
            return Result<LoginResponse>.Failure(400, "Invalid credentials");
        }

        var accessToken = CreateAccessToken(user);

        return Result<LoginResponse>.Success(new LoginResponse()
        {
            AccessToken = accessToken,
            RefreshToken = Guid.NewGuid().ToString(),
        });
    }

    public async Task<Result<LoginResponse>> VerifyEmail(VerifyEmailRequest req)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        if (user == null) return Result<LoginResponse>.Failure(400, "Invalid email");

        if (user.VerificationCode != req.Code) return Result<LoginResponse>.Failure(400, "Invalid code");

        user.IsVerified = true;
        await _context.SaveChangesAsync();

        var accessToken = CreateAccessToken(user);

        return Result<LoginResponse>.Success(new LoginResponse()
        {
            AccessToken = accessToken,
            RefreshToken = Guid.NewGuid().ToString(),
        });
    }

    public async Task<Result<UserResponse>> GetUser(int userId)
    {
        var user = await _context.Users
            .Select(e => new UserResponse()
            {
                Role = e.Role.ToString(),
                Username = e.Username,
                Avatar = e.Avatar,
                Email = e.Email,
                Id = e.Id,
            })
            .FirstOrDefaultAsync(e => e.Id == userId);

        if (user is null) return Result<UserResponse>.Failure(404, "user not found");

        return Result<UserResponse>.Success(user);
    }

    private string CreateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
        };

        var token = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddHours(2),
            audience: _config["Jwt:Audience"],
            issuer: _config["Jwt:Issuer"],
            signingCredentials: creds,
            claims: claims
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}