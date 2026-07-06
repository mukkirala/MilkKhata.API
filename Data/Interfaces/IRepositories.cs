using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Data.Interfaces;

// ─── Generic Repository ────────────────────────────────────────────────────────
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task<T> UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

// ─── User Repository ───────────────────────────────────────────────────────────
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByMobileAsync(string mobile, CancellationToken ct = default);
    Task<bool> MobileExistsAsync(string mobile, CancellationToken ct = default);
    Task<User?> GetWithSettingsAsync(Guid userId, CancellationToken ct = default);
}

// ─── Customer Repository ───────────────────────────────────────────────────────
public interface ICustomerRepository : IRepository<Customer>
{
    Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(
        Guid userId, string? search, int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<Customer>> GetAllByUserAsync(Guid userId, CancellationToken ct = default);
    Task<Customer?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<decimal> GetTotalOutstandingAsync(Guid userId, CancellationToken ct = default);
}

// ─── Transaction Repository ────────────────────────────────────────────────────
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<(IEnumerable<Transaction> Items, int Total)> GetByCustomerPagedAsync(
        Guid customerId, Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<Transaction>> GetRecentAsync(Guid userId, int count, CancellationToken ct = default);
    Task<decimal> GetTotalRevenueForPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<decimal> GetPaymentsReceivedForPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
}

// ─── Collection Repository ─────────────────────────────────────────────────────
public interface ICollectionRepository : IRepository<MilkCollection>
{
    Task<IEnumerable<MilkCollection>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<IEnumerable<MilkCollection>> GetByPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<IEnumerable<MilkCollection>> GetByCustomerAsync(Guid customerId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<MilkCollection?> GetByCustomerDateShiftAsync(Guid customerId, DateOnly date, string shift, CancellationToken ct = default);
    Task BulkInsertAsync(IEnumerable<MilkCollection> entries, CancellationToken ct = default);
}

// ─── Delivery Repository ───────────────────────────────────────────────────────
public interface IDeliveryRepository : IRepository<MilkDelivery>
{
    Task<IEnumerable<MilkDelivery>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<IEnumerable<MilkDelivery>> GetByPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default);
}

// ─── Staff Repository ──────────────────────────────────────────────────────────
public interface IStaffRepository : IRepository<Staff>
{
    Task<IEnumerable<Staff>> GetAllByUserAsync(Guid userId, CancellationToken ct = default);
    Task<Staff?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken ct = default);
}

// ─── Attendance Repository ─────────────────────────────────────────────────────
public interface IAttendanceRepository : IRepository<AttendanceRecord>
{
    Task<IEnumerable<AttendanceRecord>> GetByStaffMonthAsync(Guid staffId, int month, int year, CancellationToken ct = default);
    Task<IEnumerable<AttendanceRecord>> GetByDateAsync(Guid userId, DateOnly date, CancellationToken ct = default);
    Task<AttendanceRecord?> GetByStaffDateShiftAsync(Guid staffId, DateOnly date, string shift, CancellationToken ct = default);
    Task BulkUpsertAsync(IEnumerable<AttendanceRecord> records, CancellationToken ct = default);
}

// ─── Salary Repository ─────────────────────────────────────────────────────────
public interface ISalaryRepository : IRepository<SalaryRecord>
{
    Task<IEnumerable<SalaryRecord>> GetByMonthYearAsync(Guid userId, int month, int year, CancellationToken ct = default);
    Task<IEnumerable<SalaryRecord>> GetByStaffAsync(Guid staffId, CancellationToken ct = default);
    Task<SalaryRecord?> GetByStaffMonthYearAsync(Guid staffId, int month, int year, CancellationToken ct = default);
    Task<decimal> GetTotalAdvanceByStaffAsync(Guid staffId, int month, int year, CancellationToken ct = default);
}
// public interface IAdvancePaymentRepository : IRepository<AdvancePayment>
// {
//     Task<IEnumerable<AdvancePayment>> GetByStaffAsync(Guid staffId, CancellationToken ct = default);
// }
// ─── Unit of Work ──────────────────────────────────────────────────────────────
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    ICustomerRepository Customers { get; }
    ITransactionRepository Transactions { get; }
    ICollectionRepository Collections { get; }
    IDeliveryRepository Deliveries { get; }
    IStaffRepository Staff { get; }
    IAttendanceRepository Attendance { get; }
    ISalaryRepository Salaries { get; }
    //IAdvancePaymentRepository AdvancePayments { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}
