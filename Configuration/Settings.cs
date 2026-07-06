namespace MilkKhata.API.Configuration;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "MilkKhataAPI";
    public string Audience { get; set; } = "MilkKhataApp";
    public int ExpiresInMinutes { get; set; } = 1440; // 24 hours
    public int RefreshTokenExpiresInDays { get; set; } = 30;
}

public class AppSettings
{
    public string DatabaseConnectionString { get; set; } = string.Empty;
    public bool EnableSwagger { get; set; } = true;
    public bool EnableDetailedErrors { get; set; } = false;
    public string AllowedOrigins { get; set; } = "*";
    public string SmsProvider { get; set; } = "mock"; // mock|twilio|msg91
    public string TwilioAccountSid { get; set; } = string.Empty;
    public string TwilioAuthToken { get; set; } = string.Empty;
    public string TwilioFromNumber { get; set; } = string.Empty;
}
