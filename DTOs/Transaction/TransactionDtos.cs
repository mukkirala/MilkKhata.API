namespace MilkKhata.API.DTOs.Transaction;

public record CreateTransactionDto(
    Guid CustomerId,
    string Type,
    decimal? Quantity,
    decimal Amount,
    decimal? Rate,
    string? Notes,
    DateOnly? Date
);

public record UpdateTransactionDto(
    string? Type,
    decimal? Quantity,
    decimal? Amount,
    decimal? Rate,
    string? Notes,
    DateOnly? Date
);

public record TransactionDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string Type,
    decimal? Quantity,
    decimal? Rate,
    decimal Amount,
    decimal BalanceAfter,
    string? Notes,
    DateOnly Date,
    DateTime CreatedAt
);
