using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Data.Repositories;

// ─── Generic Repository ────────────────────────────────────────────────────────
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = ctx.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _set.FindAsync([id], ct);

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        => await _set.ToListAsync(ct);

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await _set.AddAsync(entity, ct);
        return entity;
    }

    public Task<T> UpdateAsync(T entity, CancellationToken ct = default)
    {
        _set.Update(entity);
        return Task.FromResult(entity);
    }

    public Task DeleteAsync(T entity, CancellationToken ct = default)
    {
        _set.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _ctx.SaveChangesAsync(ct);
}

// ─── User Repository ───────────────────────────────────────────────────────────
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<User?> GetByMobileAsync(string mobile, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(u => u.Mobile == mobile, ct);

    public async Task<bool> MobileExistsAsync(string mobile, CancellationToken ct = default)
        => await _set.AnyAsync(u => u.Mobile == mobile, ct);

    public async Task<User?> GetWithSettingsAsync(Guid userId, CancellationToken ct = default)
        => await _set.Include(u => u.Settings).FirstOrDefaultAsync(u => u.Id == userId, ct);
}

// ─── Customer Repository ───────────────────────────────────────────────────────
public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<(IEnumerable<Customer> Items, int Total)> GetPagedAsync(
        Guid userId, string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _set.Where(c => c.UserId == userId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(s) || c.Mobile.Contains(s));
        }
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<IEnumerable<Customer>> GetAllByUserAsync(Guid userId, CancellationToken ct = default)
        => await _set.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<Customer?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, ct);

    public async Task<decimal> GetTotalOutstandingAsync(Guid userId, CancellationToken ct = default)
        => await _set.Where(c => c.UserId == userId && c.Balance > 0).SumAsync(c => c.Balance, ct);
}

// ─── Transaction Repository ────────────────────────────────────────────────────
public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<(IEnumerable<Transaction> Items, int Total)> GetByCustomerPagedAsync(
        Guid customerId, Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _set.Where(t => t.CustomerId == customerId && t.UserId == userId);
        if (from.HasValue) query = query.Where(t => t.Date >= from.Value);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value);
        var total = await query.CountAsync(ct);
        var items = await query.Include(t => t.Customer)
            .OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<IEnumerable<Transaction>> GetRecentAsync(Guid userId, int count, CancellationToken ct = default)
        => await _set.Include(t => t.Customer)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count).ToListAsync(ct);

    public async Task<decimal> GetTotalRevenueForPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _set.Where(t => t.UserId == userId && t.Type == "milk_given" && t.Date >= from && t.Date <= to)
            .SumAsync(t => t.Amount, ct);

    public async Task<decimal> GetPaymentsReceivedForPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _set.Where(t => t.UserId == userId && t.Type == "payment_received" && t.Date >= from && t.Date <= to)
            .SumAsync(t => t.Amount, ct);
}

// ─── Collection Repository ─────────────────────────────────────────────────────
public class CollectionRepository : Repository<MilkCollection>, ICollectionRepository
{
    public CollectionRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<MilkCollection>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default)
        => await _set.Include(c => c.Customer)
            .Where(c => c.UserId == userId && c.Date == date)
            .OrderBy(c => c.Shift).ThenBy(c => c.Customer.Name)
            .ToListAsync(ct);

    public async Task<IEnumerable<MilkCollection>> GetByPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _set.Include(c => c.Customer)
            .Where(c => c.UserId == userId && c.Date >= from && c.Date <= to)
            .OrderByDescending(c => c.Date).ThenBy(c => c.Shift)
            .ToListAsync(ct);

    public async Task<IEnumerable<MilkCollection>> GetByCustomerAsync(Guid customerId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _set.Where(c => c.CustomerId == customerId && c.Date >= from && c.Date <= to)
            .OrderByDescending(c => c.Date).ToListAsync(ct);

    public async Task<MilkCollection?> GetByCustomerDateShiftAsync(Guid customerId, DateOnly date, string shift, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Date == date && c.Shift == shift, ct);

    public async Task BulkInsertAsync(IEnumerable<MilkCollection> entries, CancellationToken ct = default)
    {
        await _set.AddRangeAsync(entries, ct);
    }
}

// ─── Delivery Repository ───────────────────────────────────────────────────────
public class DeliveryRepository : Repository<MilkDelivery>, IDeliveryRepository
{
    public DeliveryRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<MilkDelivery>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default)
        => await _set.Include(d => d.Customer)
            .Where(d => d.UserId == userId && d.Date == date)
            .OrderBy(d => d.Shift).ThenBy(d => d.Customer.Name)
            .ToListAsync(ct);

    public async Task<IEnumerable<MilkDelivery>> GetByPeriodAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _set.Include(d => d.Customer)
            .Where(d => d.UserId == userId && d.Date >= from && d.Date <= to)
            .OrderByDescending(d => d.Date).ToListAsync(ct);
}

// ─── Staff Repository ──────────────────────────────────────────────────────────
public class StaffRepository : Repository<Staff>, IStaffRepository
{
    public StaffRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Staff>> GetAllByUserAsync(Guid userId, CancellationToken ct = default)
        => await _set.Where(s => s.UserId == userId && s.IsActive)
            .OrderBy(s => s.Name).ToListAsync(ct);

    public async Task<Staff?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);
}

// ─── Attendance Repository ─────────────────────────────────────────────────────
public class AttendanceRepository : Repository<AttendanceRecord>, IAttendanceRepository
{
    public AttendanceRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<AttendanceRecord>> GetByStaffMonthAsync(Guid staffId, int month, int year, CancellationToken ct = default)
        => await _set.Where(a => a.StaffId == staffId && a.Date.Month == month && a.Date.Year == year)
            .OrderBy(a => a.Date).ToListAsync(ct);

    public async Task<IEnumerable<AttendanceRecord>> GetByDateAsync(Guid userId, DateOnly date, CancellationToken ct = default)
        => await _set.Include(a => a.Staff)
            .Where(a => a.UserId == userId && a.Date == date)
            .ToListAsync(ct);

    public async Task<AttendanceRecord?> GetByStaffDateShiftAsync(Guid staffId, DateOnly date, string shift, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(a => a.StaffId == staffId && a.Date == date && a.Shift == shift, ct);

    public async Task BulkUpsertAsync(IEnumerable<AttendanceRecord> records, CancellationToken ct = default)
    {
        foreach (var record in records)
        {
            var existing = await GetByStaffDateShiftAsync(record.StaffId, record.Date, record.Shift, ct);
            if (existing != null)
            {
                existing.Status = record.Status;
                existing.Notes = record.Notes;
                _set.Update(existing);
            }
            else
            {
                await _set.AddAsync(record, ct);
            }
        }
    }
}

// ─── Salary Repository ─────────────────────────────────────────────────────────
public class SalaryRepository : Repository<SalaryRecord>, ISalaryRepository
{
    public SalaryRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<SalaryRecord>> GetByMonthYearAsync(Guid userId, int month, int year, CancellationToken ct = default)
        => await _set.Include(s => s.Staff)
            .Where(s => s.UserId == userId && s.Month == month && s.Year == year)
            .OrderBy(s => s.Staff.Name).ToListAsync(ct);

    public async Task<IEnumerable<SalaryRecord>> GetByStaffAsync(Guid staffId, CancellationToken ct = default)
        => await _set.Where(s => s.StaffId == staffId)
            .OrderByDescending(s => s.Year).ThenByDescending(s => s.Month)
            .ToListAsync(ct);

    public async Task<SalaryRecord?> GetByStaffMonthYearAsync(Guid staffId, int month, int year, CancellationToken ct = default)
        => await _set.FirstOrDefaultAsync(s => s.StaffId == staffId && s.Month == month && s.Year == year, ct);

    public async Task<decimal> GetTotalAdvanceByStaffAsync(Guid staffId, int month, int year, CancellationToken ct = default)
        => await _ctx.AdvancePayments
            .Where(a => a.StaffId == staffId && a.Date.Month == month && a.Date.Year == year)
            .SumAsync(a => a.Amount, ct);
}

// ─── Unit of Work ──────────────────────────────────────────────────────────────
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;
    private IDbContextTransaction? _transaction;

    public IUserRepository Users { get; }
    public ICustomerRepository Customers { get; }
    public ITransactionRepository Transactions { get; }
    public ICollectionRepository Collections { get; }
    public IDeliveryRepository Deliveries { get; }
    public IStaffRepository Staff { get; }
    public IAttendanceRepository Attendance { get; }
    public ISalaryRepository Salaries { get; }

    public UnitOfWork(AppDbContext ctx)
    {
        _ctx = ctx;
        Users = new UserRepository(ctx);
        Customers = new CustomerRepository(ctx);
        Transactions = new TransactionRepository(ctx);
        Collections = new CollectionRepository(ctx);
        Deliveries = new DeliveryRepository(ctx);
        Staff = new StaffRepository(ctx);
        Attendance = new AttendanceRepository(ctx);
        Salaries = new SalaryRepository(ctx);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _ctx.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
        => _transaction = await _ctx.Database.BeginTransactionAsync(ct);

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _ctx.Dispose();
    }
}
