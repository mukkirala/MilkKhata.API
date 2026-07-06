using Microsoft.EntityFrameworkCore;
using MilkKhata.API.Data;

namespace MilkKhata.API.BackgroundServices;

public class DailyReminderService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyReminderService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(1);

    public DailyReminderService(
        IServiceScopeFactory scopeFactory,
        ILogger<DailyReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger       = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DailyReminderService started.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await RunTasksAsync(stoppingToken); }
            catch (Exception ex) { _logger.LogError(ex, "Error in DailyReminderService"); }
            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task RunTasksAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var ctx   = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var today = DateOnly.FromDateTime(DateTime.Today);

        var customersWithBalance = await ctx.Customers
            .Where(c => c.IsActive && c.Balance > 500)
            .CountAsync(ct);

        if (customersWithBalance > 0)
            _logger.LogInformation("{Count} customers with balance > 500 — reminders due", customersWithBalance);

        if (today.Day == 1)
        {
            var prevMonth = today.Month == 1 ? 12 : today.Month - 1;
            var prevYear  = today.Month == 1 ? today.Year - 1 : today.Year;
            var unpaid    = await ctx.SalaryRecords
                .Where(s => s.Month == prevMonth && s.Year == prevYear && s.Status != "paid")
                .CountAsync(ct);
            if (unpaid > 0)
                _logger.LogInformation("{Count} unpaid salary records for {Month}/{Year}", unpaid, prevMonth, prevYear);
        }

        var todayCollections = await ctx.MilkCollections.Where(c => c.Date == today).CountAsync(ct);
        if (todayCollections == 0 && DateTime.UtcNow.Hour >= 10)
            _logger.LogWarning("No milk collection entries for today {Date}", today);
    }
}
