namespace MilkKhata.API.DTOs.Auth;

public record RegisterDto(
    string Name,
    string Mobile,
    string Password,
    string BusinessName,
    string BusinessType
);

public record LoginDto(
    string Mobile,
    string Password
);

public record VerifyOtpDto(
    string Mobile,
    string Otp
);

public record ForgotPasswordDto(string Mobile);

public record ResetPasswordDto(
    string Mobile,
    string Otp,
    string NewPassword
);

public record UpdateProfileDto(
    string? Name,
    string? Email,
    string? BusinessName,
    string? BusinessAddress,
    string? ProfileImage
);

public record AuthResponseDto(
    string Token,
    string RefreshToken,
    UserDto User
);

public record UserDto(
    Guid Id,
    string Name,
    string Mobile,
    string? Email,
    string BusinessName,
    string? BusinessAddress,
    string BusinessType,
    string? ProfileImage,
    DateTime CreatedAt
);
