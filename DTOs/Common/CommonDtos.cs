namespace MilkKhata.API.DTOs.Common;

public record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Message = null,
    List<string>? Errors = null
);

public record PaginatedResponse<T>(
    List<T> Items,
    int Total,
    int Page,
    int PageSize,
    int TotalPages
);

public record FilterParams(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    string? From = null,
    string? To = null,
    string? SortBy = null,
    string? SortOrder = "asc"
);

public record MessageDto(string Message);
