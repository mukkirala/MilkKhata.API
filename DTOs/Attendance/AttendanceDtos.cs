namespace MilkKhata.API.DTOs.Attendance;

public record CreateAttendanceDto(
    Guid StaffId,
    DateOnly Date,
    string Status,
    string Shift,
    string? Notes
);

public record BulkAttendanceDto(List<CreateAttendanceDto> Records);

public record AttendanceRecordDto(
    Guid Id,
    Guid StaffId,
    string StaffName,
    DateOnly Date,
    string Status,
    string Shift,
    string? Notes,
    DateTime CreatedAt
);

public record MonthlyAttendanceSummaryDto(
    Guid StaffId,
    string StaffName,
    int Month,
    int Year,
    int Present,
    int Absent,
    int HalfDay,
    int PaidLeave,
    int TotalWorkingDays,
    decimal AttendancePercentage
);
