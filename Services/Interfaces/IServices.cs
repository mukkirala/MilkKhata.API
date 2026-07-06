using MilkKhata.API.DTOs.Auth;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Customer;
using MilkKhata.API.DTOs.Transaction;
using MilkKhata.API.DTOs.Collection;
using MilkKhata.API.DTOs.Delivery;
using MilkKhata.API.DTOs.Staff;
using MilkKhata.API.DTOs.Attendance;
using MilkKhata.API.DTOs.Salary;
using MilkKhata.API.DTOs.Report;

namespace MilkKhata.API.Services.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<MessageDto>> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<ApiResponse<AuthResponseDto>> VerifyOtpAsync(VerifyOtpDto dto, CancellationToken ct = default);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> ForgotPasswordAsync(string mobile, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default);
    Task<ApiResponse<UserDto>> GetProfileAsync(Guid userId, CancellationToken ct = default);
    Task<ApiResponse<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken ct = default);
}

public interface ICustomerService
{
    Task<ApiResponse<PaginatedResponse<CustomerDto>>> GetAllAsync(Guid userId, int page, int pageSize, string? search, CancellationToken ct = default);
    Task<ApiResponse<CustomerDto>> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<ApiResponse<CustomerDto>> CreateAsync(Guid userId, CreateCustomerDto dto, CancellationToken ct = default);
    Task<ApiResponse<CustomerDto>> UpdateAsync(Guid id, Guid userId, UpdateCustomerDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<ApiResponse<PaginatedResponse<TransactionDto>>> GetTransactionsAsync(Guid customerId, Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default);
}

public interface ITransactionService
{
    Task<ApiResponse<TransactionDto>> CreateAsync(Guid userId, CreateTransactionDto dto, CancellationToken ct = default);
    Task<ApiResponse<TransactionDto>> UpdateAsync(Guid id, Guid userId, UpdateTransactionDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
}

public interface ICollectionService
{
    Task<ApiResponse<DailyCollectionDto>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<ApiResponse<PaginatedResponse<CollectionEntryDto>>> GetHistoryAsync(Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default);
    Task<ApiResponse<CollectionEntryDto>> CreateAsync(Guid userId, CreateCollectionDto dto, CancellationToken ct = default);
    Task<ApiResponse<List<CollectionEntryDto>>> BulkCreateAsync(Guid userId, List<CreateCollectionDto> dtos, CancellationToken ct = default);
    Task<ApiResponse<CollectionEntryDto>> UpdateAsync(Guid id, Guid userId, UpdateCollectionDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<ApiResponse<MonthlySummaryDto>> GetMonthlySummaryAsync(Guid userId, int month, int year, CancellationToken ct = default);
}

public interface IDeliveryService
{
    Task<ApiResponse<DailyDeliveryDto>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<ApiResponse<PaginatedResponse<DeliveryEntryDto>>> GetHistoryAsync(Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default);
    Task<ApiResponse<DeliveryEntryDto>> CreateAsync(Guid userId, CreateDeliveryDto dto, CancellationToken ct = default);
    Task<ApiResponse<DeliveryEntryDto>> UpdateAsync(Guid id, Guid userId, UpdateCollectionDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
}

public interface IStaffService
{
    Task<ApiResponse<List<StaffDto>>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<ApiResponse<StaffDto>> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<ApiResponse<StaffDto>> CreateAsync(Guid userId, CreateStaffDto dto, CancellationToken ct = default);
    Task<ApiResponse<StaffDto>> UpdateAsync(Guid id, Guid userId, UpdateStaffDto dto, CancellationToken ct = default);
    Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
}

public interface IAttendanceService
{
    Task<ApiResponse<List<AttendanceRecordDto>>> GetByStaffMonthAsync(Guid staffId, int month, int year, CancellationToken ct = default);
    Task<ApiResponse<List<AttendanceRecordDto>>> GetByDateAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<ApiResponse<AttendanceRecordDto>> MarkAsync(Guid userId, CreateAttendanceDto dto, CancellationToken ct = default);
    Task<ApiResponse<List<AttendanceRecordDto>>> BulkMarkAsync(Guid userId, BulkAttendanceDto dto, CancellationToken ct = default);
    Task<ApiResponse<MonthlyAttendanceSummaryDto>> GetMonthlyReportAsync(Guid staffId, int month, int year, CancellationToken ct = default);
}

public interface ISalaryService
{
    Task<ApiResponse<List<SalaryRecordDto>>> GetByMonthYearAsync(Guid userId, int month, int year, CancellationToken ct = default);
    Task<ApiResponse<List<SalaryRecordDto>>> GetByStaffAsync(Guid staffId, CancellationToken ct = default);
    Task<ApiResponse<List<SalaryRecordDto>>> GenerateAsync(Guid userId, int month, int year, CancellationToken ct = default);
    Task<ApiResponse<SalaryRecordDto>> MarkPaidAsync(Guid id, Guid userId, MarkSalaryPaidDto dto, CancellationToken ct = default);
    // Task<ApiResponse<AdvancePaymentDto>> GiveAdvanceAsync(Guid userId, GiveAdvanceDto dto, CancellationToken ct = default);
    // Task<ApiResponse<List<AdvancePaymentDto>>> GetAdvancesAsync(Guid staffId, CancellationToken ct = default);
}

public interface IReportService
{
    Task<ApiResponse<DashboardStatsDto>> GetDashboardAsync(Guid userId, CancellationToken ct = default);
    Task<ApiResponse<DailyReportDto>> GetDailyReportAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<ApiResponse<List<DailyReportDto>>> GetWeeklyReportAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<ApiResponse<MonthlyReportDto>> GetMonthlyReportAsync(Guid userId, int month, int year, CancellationToken ct = default);
    Task<ApiResponse<CustomerReportDto>> GetCustomerReportAsync(Guid customerId, Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
}

public interface IJwtService
{
    string GenerateToken(Guid userId, string mobile, string businessName);
    string GenerateRefreshToken();
    Guid? ValidateToken(string token);
}

public interface ISmsService
{
    Task<bool> SendOtpAsync(string mobile, string otp, CancellationToken ct = default);
    Task<bool> SendMessageAsync(string mobile, string message, CancellationToken ct = default);
}
