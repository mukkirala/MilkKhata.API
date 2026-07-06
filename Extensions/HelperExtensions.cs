using MilkKhata.API.DTOs.Common;

namespace MilkKhata.API.Extensions;

public static class ApiResponseExtensions
{
    public static ApiResponse<T> Ok<T>(T data, string? message = null)
        => new ApiResponse<T>(true, data, message);

    public static ApiResponse<T> Fail<T>(string message, List<string>? errors = null)
        => new ApiResponse<T>(false, default, message, errors);

    public static ApiResponse<MessageDto> OkMessage(string message)
        => new ApiResponse<MessageDto>(true, new MessageDto(message));

    public static ApiResponse<MessageDto> FailMessage(string message)
        => new ApiResponse<MessageDto>(false, null, message);
}

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this System.Security.Claims.ClaimsPrincipal user)
    {
        var sub = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
               ?? user.FindFirst("sub")?.Value;
        if (sub == null || !Guid.TryParse(sub, out var id))
            throw new UnauthorizedAccessException("User ID not found in token.");
        return id;
    }

    public static string GetMobile(this System.Security.Claims.ClaimsPrincipal user)
        => user.FindFirst("mobile")?.Value ?? string.Empty;

    public static string GetBusinessName(this System.Security.Claims.ClaimsPrincipal user)
        => user.FindFirst("businessName")?.Value ?? string.Empty;
}

public static class DateExtensions
{
    public static DateOnly ToDateOnly(this DateTime dt)
        => DateOnly.FromDateTime(dt);

    public static DateOnly FirstDayOfMonth(this DateOnly d)
        => new DateOnly(d.Year, d.Month, 1);

    public static DateOnly LastDayOfMonth(this DateOnly d)
        => new DateOnly(d.Year, d.Month, DateTime.DaysInMonth(d.Year, d.Month));

    public static bool IsToday(this DateOnly d)
        => d == DateOnly.FromDateTime(DateTime.Today);
}

public static class PaginationExtensions
{
    public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int page, int pageSize)
        => query.Skip((Math.Max(1, page) - 1) * pageSize).Take(pageSize);

    public static int TotalPages(int total, int pageSize)
        => (int)Math.Ceiling(total / (double)Math.Max(1, pageSize));
}
