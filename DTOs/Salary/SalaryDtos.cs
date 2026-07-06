namespace MilkKhata.API.DTOs.Salary;

public record SalaryRecordDto(
    Guid Id,
    Guid StaffId,
    string StaffName,
    int Month,
    int Year,
    decimal BaseSalary,
    int DaysWorked,
    decimal AdvanceGiven,
    decimal Deductions,
    decimal Bonus,
    decimal TotalPayable,
    decimal AmountPaid,
    decimal RemainingAmount,
    string Status,
    DateOnly? PaymentDate,
    string? Notes,
    DateTime CreatedAt
);

public record MarkSalaryPaidDto(decimal Amount, string? Notes);

public record GiveAdvanceDto(
    Guid StaffId,
    decimal Amount,
    DateOnly Date,
    string? Notes
);

public record AdvancePaymentDto(
    Guid Id,
    Guid StaffId,
    string StaffName,
    decimal Amount,
    DateOnly Date,
    string? Notes,
    DateTime CreatedAt
);
