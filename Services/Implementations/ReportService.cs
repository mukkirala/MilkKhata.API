using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Report;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Services.Implementations;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;
    public ReportService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<DashboardStatsDto>> GetDashboardAsync(Guid userId, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var customers = (await _uow.Customers.GetAllByUserAsync(userId, ct)).ToList();
        var totalCustomers  = customers.Count;
        var activeCustomers = customers.Count(c => c.IsActive);
        var outstanding     = customers.Where(c => c.Balance > 0).Sum(c => c.Balance);

        var todayCollections = (await _uow.Collections.GetDailyAsync(userId, today, ct)).ToList();
        var todayMorning = todayCollections.Where(c => c.Shift == "morning").Sum(c => c.Quantity);
        var todayEvening = todayCollections.Where(c => c.Shift == "evening").Sum(c => c.Quantity);

        var todayDeliveries = (await _uow.Deliveries.GetDailyAsync(userId, today, ct)).ToList();
        var todayDelivery   = todayDeliveries.Sum(d => d.Quantity);

        var todayRevenue   = await _uow.Transactions.GetTotalRevenueForPeriodAsync(userId, today, today, ct);
        var monthlyRevenue = await _uow.Transactions.GetTotalRevenueForPeriodAsync(userId, monthStart, today, ct);

        var collectionTrend = new List<TrendPointDto>();
        var revenueTrend    = new List<TrendPointDto>();
        for (int i = 6; i >= 0; i--)
        {
            var date         = today.AddDays(-i);
            var dayColls     = (await _uow.Collections.GetDailyAsync(userId, date, ct)).ToList();
            var dayRevenue   = await _uow.Transactions.GetTotalRevenueForPeriodAsync(userId, date, date, ct);
            collectionTrend.Add(new TrendPointDto(date.ToString("yyyy-MM-dd"), dayColls.Sum(c => c.Quantity)));
            revenueTrend.Add(new TrendPointDto(date.ToString("yyyy-MM-dd"), dayRevenue));
        }

        var recentTxs = (await _uow.Transactions.GetRecentAsync(userId, 10, ct))
            .Select(t => new RecentTransactionDto(
                t.Id, t.Customer?.Name ?? string.Empty, t.Type, t.Amount,
                t.Date.ToString("yyyy-MM-dd")))
            .ToList();

        return new ApiResponse<DashboardStatsDto>(true, new DashboardStatsDto(
            totalCustomers, activeCustomers,
            todayMorning, todayEvening, todayMorning + todayEvening,
            todayDelivery, todayRevenue, outstanding, monthlyRevenue,
            collectionTrend, revenueTrend, recentTxs));
    }

    public async Task<ApiResponse<DailyReportDto>> GetDailyReportAsync(Guid userId, DateOnly date, CancellationToken ct = default)
    {
        var collections = (await _uow.Collections.GetDailyAsync(userId, date, ct)).ToList();
        var deliveries  = (await _uow.Deliveries.GetDailyAsync(userId, date, ct)).ToList();
        var revenue     = await _uow.Transactions.GetTotalRevenueForPeriodAsync(userId, date, date, ct);
        var payments    = await _uow.Transactions.GetPaymentsReceivedForPeriodAsync(userId, date, date, ct);
        var customers   = (await _uow.Customers.GetAllByUserAsync(userId, ct)).ToList();
        var newCustomers    = customers.Count(c => DateOnly.FromDateTime(c.CreatedAt) == date);
        var activeCustomers = customers.Count(c => c.IsActive);

        return new ApiResponse<DailyReportDto>(true, new DailyReportDto(
            date,
            collections.Where(c => c.Shift == "morning").Sum(c => c.Quantity),
            collections.Where(c => c.Shift == "evening").Sum(c => c.Quantity),
            collections.Sum(c => c.Quantity),
            deliveries.Where(d => d.Shift == "morning").Sum(d => d.Quantity),
            deliveries.Where(d => d.Shift == "evening").Sum(d => d.Quantity),
            deliveries.Sum(d => d.Quantity),
            revenue, payments, newCustomers, activeCustomers));
    }

    public async Task<ApiResponse<List<DailyReportDto>>> GetWeeklyReportAsync(
        Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var reports = new List<DailyReportDto>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var result = await GetDailyReportAsync(userId, date, ct);
            if (result.Data != null) reports.Add(result.Data);
        }
        return new ApiResponse<List<DailyReportDto>>(true, reports);
    }

    public async Task<ApiResponse<MonthlyReportDto>> GetMonthlyReportAsync(
        Guid userId, int month, int year, CancellationToken ct = default)
    {
        var from = new DateOnly(year, month, 1);
        var to   = from.AddMonths(1).AddDays(-1);

        var collections = (await _uow.Collections.GetByPeriodAsync(userId, from, to, ct)).ToList();
        var deliveries  = (await _uow.Deliveries.GetByPeriodAsync(userId, from, to, ct)).ToList();
        var revenue     = await _uow.Transactions.GetTotalRevenueForPeriodAsync(userId, from, to, ct);
        var payments    = await _uow.Transactions.GetPaymentsReceivedForPeriodAsync(userId, from, to, ct);
        var customers   = (await _uow.Customers.GetAllByUserAsync(userId, ct)).ToList();
        var outstanding = customers.Where(c => c.Balance > 0).Sum(c => c.Balance);

        var daily = new List<DailyReportDto>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var r = await GetDailyReportAsync(userId, date, ct);
            if (r.Data != null) daily.Add(r.Data);
        }

        var salaries     = await _uow.Salaries.GetByMonthYearAsync(userId, month, year, ct);
        var staffExpenses = salaries.Sum(s => s.AmountPaid);

        return new ApiResponse<MonthlyReportDto>(true, new MonthlyReportDto(
            month, year,
            collections.Sum(c => c.Quantity),
            deliveries.Sum(d => d.Quantity),
            revenue, payments, outstanding, staffExpenses,
            revenue - staffExpenses, daily));
    }

    public async Task<ApiResponse<CustomerReportDto>> GetCustomerReportAsync(
        Guid customerId, Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(customerId, userId, ct);
        if (customer == null)
            return new ApiResponse<CustomerReportDto>(false, null, "Customer not found.");

        var (txItems, total) = await _uow.Transactions
            .GetByCustomerPagedAsync(customerId, userId, from, to, 1, 1000, ct);
        var txList = txItems.ToList();

        var milkGiven     = txList.Where(t => t.Type == "milk_given").Sum(t => t.Quantity ?? 0);
        var milkReceived  = txList.Where(t => t.Type == "milk_received").Sum(t => t.Quantity ?? 0);
        var amountCharged = txList.Where(t => t.Type == "milk_given").Sum(t => t.Amount);
        var amountPaid    = txList.Where(t => t.Type == "payment_received").Sum(t => t.Amount);

        return new ApiResponse<CustomerReportDto>(true, new CustomerReportDto(
            customerId, customer.Name, milkGiven, milkReceived,
            amountCharged, amountPaid, customer.Balance, total));
    }
}
