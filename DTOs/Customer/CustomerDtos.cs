namespace MilkKhata.API.DTOs.Customer;

public record CreateCustomerDto(
    string Name,
    string Mobile,
    string? Address,
    string MilkType,
    decimal RatePerLiter,
    string? Notes
);

public record UpdateCustomerDto(
    string? Name,
    string? Mobile,
    string? Address,
    string? MilkType,
    decimal? RatePerLiter,
    string? Notes,
    bool? IsActive
);

public record CustomerDto(
    Guid Id,
    string Name,
    string Mobile,
    string? Address,
    string MilkType,
    decimal RatePerLiter,
    decimal Balance,
    decimal TotalMilkGiven,
    decimal TotalMilkReceived,
    string? Notes,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CustomerSummaryDto(
    Guid Id,
    string Name,
    string Mobile,
    string MilkType,
    decimal RatePerLiter,
    decimal Balance,
    bool IsActive
);
