using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MilkKhata.API.Configuration;
using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.DTOs.Auth;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.Models.Entities;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Services.Implementations;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;

    public JwtService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GenerateToken(Guid userId, string mobile, string businessName)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("mobile", mobile),
            new Claim("businessName", businessName),
        };
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiresInMinutes),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public Guid? ValidateToken(string token)
    {
        try
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero,
            }, out _);
            var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return sub != null ? Guid.Parse(sub) : null;
        }
        catch { return null; }
    }
}

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IJwtService _jwt;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUnitOfWork uow, IJwtService jwt, ILogger<AuthService> logger)
    {
        _uow = uow;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task<ApiResponse<MessageDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        if (await _uow.Users.MobileExistsAsync(dto.Mobile, ct))
            return new ApiResponse<MessageDto>(false, null, "Mobile number already registered.");

        var otp = GenerateOtp();
        var user = new User
        {
            Name = dto.Name,
            Mobile = dto.Mobile,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            BusinessName = dto.BusinessName,
            BusinessType = dto.BusinessType,
            Otp = otp,
            OtpExpiresAt = DateTime.UtcNow.AddMinutes(10),
            Settings = new UserSettings(),
        };
        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("New user registered: {Mobile}. OTP: {Otp}", dto.Mobile, otp);
        return new ApiResponse<MessageDto>(true, new MessageDto($"OTP sent to {dto.Mobile}. Demo OTP: {otp}"));
    }

    public async Task<ApiResponse<AuthResponseDto>> VerifyOtpAsync(VerifyOtpDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByMobileAsync(dto.Mobile, ct);
        if (user == null) return new ApiResponse<AuthResponseDto>(false, null, "User not found.");
        if (user.Otp != dto.Otp || user.OtpExpiresAt < DateTime.UtcNow)
            return new ApiResponse<AuthResponseDto>(false, null, "Invalid or expired OTP.");
        user.IsVerified = true;
        user.Otp = null;
        user.OtpExpiresAt = null;
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return BuildAuthResponse(user);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByMobileAsync(dto.Mobile, ct);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return new ApiResponse<AuthResponseDto>(false, null, "Invalid mobile number or password.");
        if (!user.IsActive)
            return new ApiResponse<AuthResponseDto>(false, null, "Account is inactive.");
        return BuildAuthResponse(user);
    }

    public async Task<ApiResponse<MessageDto>> ForgotPasswordAsync(string mobile, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByMobileAsync(mobile, ct);
        if (user == null) return new ApiResponse<MessageDto>(false, null, "No account found with this mobile number.");
        var otp = GenerateOtp();
        user.Otp = otp;
        user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        _logger.LogInformation("Password reset OTP for {Mobile}: {Otp}", mobile, otp);
        return new ApiResponse<MessageDto>(true, new MessageDto($"OTP sent to {mobile}. Demo OTP: {otp}"));
    }

    public async Task<ApiResponse<MessageDto>> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByMobileAsync(dto.Mobile, ct);
        if (user == null) return new ApiResponse<MessageDto>(false, null, "User not found.");
        if (user.Otp != dto.Otp || user.OtpExpiresAt < DateTime.UtcNow)
            return new ApiResponse<MessageDto>(false, null, "Invalid or expired OTP.");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.Otp = null;
        user.OtpExpiresAt = null;
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Password reset successfully."));
    }

    public async Task<ApiResponse<UserDto>> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct);
        if (user == null) return new ApiResponse<UserDto>(false, null, "User not found.");
        return new ApiResponse<UserDto>(true, MapUser(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct);
        if (user == null) return new ApiResponse<UserDto>(false, null, "User not found.");
        if (dto.Name != null) user.Name = dto.Name;
        if (dto.Email != null) user.Email = dto.Email;
        if (dto.BusinessName != null) user.BusinessName = dto.BusinessName;
        if (dto.BusinessAddress != null) user.BusinessAddress = dto.BusinessAddress;
        if (dto.ProfileImage != null) user.ProfileImage = dto.ProfileImage;
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<UserDto>(true, MapUser(user));
    }

    private ApiResponse<AuthResponseDto> BuildAuthResponse(User user)
    {
        var token = _jwt.GenerateToken(user.Id, user.Mobile, user.BusinessName);
        var refresh = _jwt.GenerateRefreshToken();
        return new ApiResponse<AuthResponseDto>(true, new AuthResponseDto(token, refresh, MapUser(user)));
    }

    private static UserDto MapUser(User u) => new(
        u.Id, u.Name, u.Mobile, u.Email, u.BusinessName,
        u.BusinessAddress, u.BusinessType, u.ProfileImage, u.CreatedAt);

    private static string GenerateOtp() => Random.Shared.Next(100000, 999999).ToString();
}
