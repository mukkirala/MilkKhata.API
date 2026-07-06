using Microsoft.EntityFrameworkCore;
using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Data.Repositories;

// ─── AdvancePayment Repository (standalone access) ─────────────────────────────
public class AdvancePaymentRepository : Repository<AdvancePayment>
{
    public AdvancePaymentRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<AdvancePayment>> GetByStaffAsync(
        Guid staffId, CancellationToken ct = default) =>
        await _set.Include(a => a.Staff)
            .Where(a => a.StaffId == staffId)
            .OrderByDescending(a => a.Date)
            .ToListAsync(ct);

    public async Task<decimal> GetTotalForMonthAsync(
        Guid staffId, int month, int year, CancellationToken ct = default) =>
        await _set.Where(a => a.StaffId == staffId &&
                              a.Date.Month == month &&
                              a.Date.Year == year)
            .SumAsync(a => a.Amount, ct);
}

// ─── Extended UnitOfWork with AdvancePayments ──────────────────────────────────
public interface IAdvancePaymentRepository : IRepository<AdvancePayment>
{
    Task<IEnumerable<AdvancePayment>> GetByStaffAsync(Guid staffId, CancellationToken ct = default);
    Task<decimal> GetTotalForMonthAsync(Guid staffId, int month, int year, CancellationToken ct = default);
}

public class AdvancePaymentRepositoryImpl : Repository<AdvancePayment>, IAdvancePaymentRepository
{
    public AdvancePaymentRepositoryImpl(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<AdvancePayment>> GetByStaffAsync(
        Guid staffId, CancellationToken ct = default) =>
        await _set.Include(a => a.Staff)
            .Where(a => a.StaffId == staffId)
            .OrderByDescending(a => a.Date)
            .ToListAsync(ct);

    public async Task<decimal> GetTotalForMonthAsync(
        Guid staffId, int month, int year, CancellationToken ct = default) =>
        await _set.Where(a => a.StaffId == staffId &&
                              a.Date.Month == month &&
                              a.Date.Year == year)
            .SumAsync(a => a.Amount, ct);
}
