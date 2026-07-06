using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Services.Implementations;

public class MockSmsService : ISmsService
{
    private readonly ILogger<MockSmsService> _logger;
    public MockSmsService(ILogger<MockSmsService> logger) => _logger = logger;

    public Task<bool> SendOtpAsync(string mobile, string otp, CancellationToken ct = default)
    {
        _logger.LogWarning("[MOCK SMS] OTP for {Mobile}: {Otp}", mobile, otp);
        return Task.FromResult(true);
    }

    public Task<bool> SendMessageAsync(string mobile, string message, CancellationToken ct = default)
    {
        _logger.LogWarning("[MOCK SMS] To {Mobile}: {Message}", mobile, message);
        return Task.FromResult(true);
    }
}

public class Msg91SmsService : ISmsService
{
    private readonly ILogger<Msg91SmsService> _logger;
    private readonly IConfiguration _config;
    private readonly HttpClient _http;

    public Msg91SmsService(
        ILogger<Msg91SmsService> logger,
        IConfiguration config,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _config = config;
        _http   = httpClientFactory.CreateClient("msg91");
    }

    public async Task<bool> SendOtpAsync(string mobile, string otp, CancellationToken ct = default)
    {
        var authKey    = _config["Sms:Msg91AuthKey"];
        var templateId = _config["Sms:Msg91TemplateId"];
        if (string.IsNullOrEmpty(authKey))
        {
            _logger.LogWarning("MSG91 auth key not configured. OTP: {Otp}", otp);
            return true;
        }
        try
        {
            var payload = new { template_id = templateId, mobile = $"91{mobile}", authkey = authKey, otp };
            var response = await _http.PostAsJsonAsync("https://control.msg91.com/api/v5/otp", payload, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS send failed for {Mobile}", mobile);
            return false;
        }
    }

    public async Task<bool> SendMessageAsync(string mobile, string message, CancellationToken ct = default)
    {
        var authKey  = _config["Sms:Msg91AuthKey"];
        var senderId = _config["Sms:Msg91SenderId"] ?? "MILKKH";
        if (string.IsNullOrEmpty(authKey)) return true;
        try
        {
            var url = $"https://api.msg91.com/api/sendhttp.php?authkey={authKey}&mobiles=91{mobile}" +
                      $"&message={Uri.EscapeDataString(message)}&sender={senderId}&route=4&country=91";
            var response = await _http.GetAsync(url, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS message failed for {Mobile}", mobile);
            return false;
        }
    }
}
