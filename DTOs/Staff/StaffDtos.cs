namespace MilkKhata.API.DTOs.Staff;

public record CreateStaffDto(
    string Name,
    string Mobile,
    string? Address,
    string Role,
    decimal Salary,
    string SalaryType,
    DateOnly JoinDate,
    string? Notes
);

public record UpdateStaffDto(
    string? Name,
    string? Mobile,
    string? Address,
    string? Role,
    decimal? Salary,
    string? SalaryType,
    string? Notes,
    bool? IsActive
);

public record StaffDto(
    Guid Id,
    string Name,
    string Mobile,
    string? Address,
    string Role,
    decimal Salary,
    string SalaryType,
    DateOnly JoinDate,
    string? Notes,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
