namespace MilkKhata.API.DTOs.Delivery;

public record CreateDeliveryDto(
    Guid CustomerId,
    DateOnly Date,
    string Shift,
    decimal Quantity,
    decimal Rate,
    string? Notes
);

public record DeliveryEntryDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    DateOnly Date,
    string Shift,
    decimal Quantity,
    decimal Rate,
    decimal Amount,
    string? Notes,
    DateTime CreatedAt
);

public record DailyDeliveryDto(
    DateOnly Date,
    List<DeliveryEntryDto> Morning,
    List<DeliveryEntryDto> Evening,
    decimal TotalQuantity,
    decimal TotalAmount
);
