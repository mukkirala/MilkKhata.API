namespace MilkKhata.API.DTOs.Collection;

public record CreateCollectionDto(
    Guid CustomerId,
    DateOnly Date,
    string Shift,
    decimal Quantity,
    decimal Rate,
    string MilkType,
    decimal? Fat,
    decimal? Snf,
    string? Notes
);

public record UpdateCollectionDto(
    decimal? Quantity,
    decimal? Rate,
    decimal? Fat,
    decimal? Snf,
    string? Notes
);

public record CollectionEntryDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    DateOnly Date,
    string Shift,
    decimal Quantity,
    decimal Rate,
    decimal Amount,
    string MilkType,
    decimal? Fat,
    decimal? Snf,
    string? Notes,
    DateTime CreatedAt
);

public record DailyCollectionDto(
    DateOnly Date,
    List<CollectionEntryDto> Morning,
    List<CollectionEntryDto> Evening,
    decimal TotalMorning,
    decimal TotalEvening,
    decimal TotalQuantity,
    decimal TotalAmount
);

public record MonthlySummaryDto(
    int Month,
    int Year,
    decimal TotalQuantity,
    decimal TotalAmount,
    List<DailyBreakdownDto> DailyBreakdown
);

public record DailyBreakdownDto(
    DateOnly Date,
    decimal MorningQuantity,
    decimal EveningQuantity,
    decimal TotalQuantity,
    decimal TotalAmount
);
