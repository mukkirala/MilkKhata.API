using MilkKhata.API.Data;
using MilkKhata.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MilkKhata.API.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext ctx, ILogger logger)
    {
        // Only seed if no users exist
        if (await ctx.Users.AnyAsync()) return;

        logger.LogInformation("🌱 Seeding demo data...");

        // ── Demo User ──────────────────────────────────────────────────────────
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = "Ramesh Dairy",
            Mobile = "9999999999",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234"),
            BusinessName = "Shree Ramesh Dairy Farm",
            BusinessAddress = "12, Dairy Colony, Pune - 411001",
            BusinessType = "farm",
            IsActive = true,
            IsVerified = true,
            Settings = new UserSettings
            {
                Language = "en",
                NotificationsEnabled = true,
                CollectionReminder = true,
                PaymentReminder = true,
                DefaultMilkType = "cow",
                DefaultShift = "morning",
            }
        };
        ctx.Users.Add(user);

        // ── Demo Customers ─────────────────────────────────────────────────────
        var customers = new List<Customer>
        {
            new() { UserId = user.Id, Name = "Ramesh Kumar",   Mobile = "9876543210", Address = "12, Gandhi Nagar, Pune",   MilkType = "cow",     RatePerLiter = 60,  Balance = 450,   TotalMilkGiven = 120 },
            new() { UserId = user.Id, Name = "Suresh Patel",   Mobile = "9765432100", Address = "45, Nehru Road, Pune",     MilkType = "buffalo", RatePerLiter = 75,  Balance = 1200,  TotalMilkGiven = 80  },
            new() { UserId = user.Id, Name = "Priya Sharma",   Mobile = "9654321009", Address = "7, MG Road, Pune",         MilkType = "mixed",   RatePerLiter = 65,  Balance = 0,     TotalMilkGiven = 60  },
            new() { UserId = user.Id, Name = "Anita Singh",    Mobile = "9543210098", Address = "23, Station Road, Pune",   MilkType = "cow",     RatePerLiter = 58,  Balance = 320,   TotalMilkGiven = 95  },
            new() { UserId = user.Id, Name = "Vijay Patil",    Mobile = "9432100987", Address = "56, Peth Area, Pune",      MilkType = "buffalo", RatePerLiter = 72,  Balance = -150,  TotalMilkGiven = 110 },
            new() { UserId = user.Id, Name = "Kavita Desai",   Mobile = "9321009876", Address = "89, Deccan Gymkhana, Pune",MilkType = "cow",     RatePerLiter = 62,  Balance = 780,   TotalMilkGiven = 75  },
            new() { UserId = user.Id, Name = "Mohan Yadav",    Mobile = "9210098765", Address = "34, Kothrud, Pune",        MilkType = "cow",     RatePerLiter = 60,  Balance = 0,     TotalMilkGiven = 50  },
        };
        ctx.Customers.AddRange(customers);

        // ── Demo Staff ─────────────────────────────────────────────────────────
        var today = DateOnly.FromDateTime(DateTime.Today);
        var staff = new List<Staff>
        {
            new() { UserId = user.Id, Name = "Mohan Das",     Mobile = "9876500001", Role = "delivery_boy",   Salary = 12000, SalaryType = "monthly", JoinDate = today.AddYears(-1)  },
            new() { UserId = user.Id, Name = "Raju Singh",    Mobile = "9876500002", Role = "collection_boy", Salary = 10000, SalaryType = "monthly", JoinDate = today.AddYears(-1)  },
            new() { UserId = user.Id, Name = "Dinesh Kumar",  Mobile = "9876500003", Role = "driver",         Salary = 15000, SalaryType = "monthly", JoinDate = today.AddMonths(-8) },
            new() { UserId = user.Id, Name = "Vinod Pandey",  Mobile = "9876500004", Role = "manager",        Salary = 22000, SalaryType = "monthly", JoinDate = today.AddYears(-2)  },
        };
        ctx.Staff.AddRange(staff);
        await ctx.SaveChangesAsync();

        // ── Demo Transactions ──────────────────────────────────────────────────
        var c1 = customers[0];
        var transactions = new List<Transaction>();
        decimal balance = 0;

        for (int i = 6; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            // Morning milk given
            var milkAmount = c1.RatePerLiter * 2.5m;
            balance += milkAmount;
            transactions.Add(new Transaction
            {
                UserId = user.Id, CustomerId = c1.Id, Type = "milk_given",
                Quantity = 2.5m, Rate = c1.RatePerLiter, Amount = milkAmount,
                BalanceAfter = balance, Date = date
            });

            // Payment received every 3 days
            if (i % 3 == 0 && balance > 0)
            {
                var payment = Math.Min(500, balance);
                balance -= payment;
                transactions.Add(new Transaction
                {
                    UserId = user.Id, CustomerId = c1.Id, Type = "payment_received",
                    Amount = payment, BalanceAfter = balance, Date = date
                });
            }
        }
        ctx.Transactions.AddRange(transactions);

        // ── Demo Collections (last 3 days) ─────────────────────────────────────
        var collections = new List<MilkCollection>();
        for (int i = 2; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            foreach (var cust in customers.Take(5))
            {
                collections.Add(new MilkCollection
                {
                    UserId = user.Id, CustomerId = cust.Id, Date = date,
                    Shift = "morning", Quantity = 2.5m, Rate = cust.RatePerLiter,
                    Amount = 2.5m * cust.RatePerLiter, MilkType = cust.MilkType
                });
                collections.Add(new MilkCollection
                {
                    UserId = user.Id, CustomerId = cust.Id, Date = date,
                    Shift = "evening", Quantity = 1.5m, Rate = cust.RatePerLiter,
                    Amount = 1.5m * cust.RatePerLiter, MilkType = cust.MilkType
                });
            }
        }
        ctx.MilkCollections.AddRange(collections);

        // ── Demo Attendance (current month) ───────────────────────────────────
        var attendance = new List<AttendanceRecord>();
        for (int day = 1; day <= today.Day; day++)
        {
            var date = new DateOnly(today.Year, today.Month, day);
            foreach (var s in staff)
            {
                attendance.Add(new AttendanceRecord
                {
                    UserId = user.Id, StaffId = s.Id, Date = date,
                    Status = day % 7 == 0 ? "absent" : "present",
                    Shift = "full_day"
                });
            }
        }
        ctx.Attendance.AddRange(attendance);

        await ctx.SaveChangesAsync();
        logger.LogInformation("✅ Demo data seeded successfully. Login: 9999999999 / demo1234");
    }
}
