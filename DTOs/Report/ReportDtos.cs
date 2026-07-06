namespace MilkKhata.API.DTOs.Report;

public record DashboardStatsDto(
    int TotalCustomers,
    int ActiveCustomers,
    decimal TodayCollectionMorning,
    decimal TodayCollectionEvening,
    decimal TodayTotalCollection,
    decimal TodayDelivery,
    decimal TodayRevenue,
    decimal OutstandingBalance,
    decimal MonthlyRevenue,
    List<TrendPointDto> CollectionTrend,
    List<TrendPointDto> RevenueTrend,
    List<RecentTransactionDto> RecentTransactions
);

public record TrendPointDto(string Date, decimal Value);

public record RecentTransactionDto(
    Guid Id,
    string CustomerName,
    string Type,
    decimal Amount,
    string Date
);

public record DailyReportDto(
    DateOnly Date,
    decimal TotalCollectionMorning,
    decimal TotalCollectionEvening,
    decimal TotalCollection,
    decimal TotalDeliveryMorning,
    decimal TotalDeliveryEvening,
    decimal TotalDelivery,
    decimal TotalRevenue,
    decimal TotalPaymentsReceived,
    int NewCustomers,
    int ActiveCustomers
);

public record MonthlyReportDto(
    int Month,
    int Year,
    decimal TotalCollection,
    decimal TotalDelivery,
    decimal TotalRevenue,
    decimal TotalPaymentsReceived,
    decimal OutstandingBalance,
    decimal StaffExpenses,
    decimal NetProfit,
    List<DailyReportDto> DailyBreakdown
);

public record CustomerReportDto(
    Guid CustomerId,
    string CustomerName,
    decimal TotalMilkGiven,
    decimal TotalMilkReceived,
    decimal TotalAmountCharged,
    decimal TotalAmountPaid,
    decimal Balance,
    int TransactionCount
);
