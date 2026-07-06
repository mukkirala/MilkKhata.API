using Microsoft.EntityFrameworkCore;
using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<MilkCollection> MilkCollections => Set<MilkCollection>();
    public DbSet<MilkDelivery> MilkDeliveries => Set<MilkDelivery>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<AttendanceRecord> Attendance => Set<AttendanceRecord>();
    public DbSet<SalaryRecord> SalaryRecords => Set<SalaryRecord>();
    public DbSet<AdvancePayment> AdvancePayments => Set<AdvancePayment>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ── User ──
        builder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Mobile).IsUnique();
            e.Property(x => x.Mobile).HasMaxLength(15).IsRequired();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.BusinessName).HasMaxLength(150).IsRequired();
            e.Property(x => x.BusinessType).HasMaxLength(30).HasDefaultValue("vendor");
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
        });

        // ── Customer ──
        builder.Entity<Customer>(e =>
        {
            e.ToTable("customers");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Mobile).HasMaxLength(15).IsRequired();
            e.Property(x => x.MilkType).HasMaxLength(20).HasDefaultValue("cow");
            e.Property(x => x.RatePerLiter).HasPrecision(8, 2);
            e.Property(x => x.Balance).HasPrecision(12, 2).HasDefaultValue(0m);
            e.Property(x => x.TotalMilkGiven).HasPrecision(12, 2).HasDefaultValue(0m);
            e.Property(x => x.TotalMilkReceived).HasPrecision(12, 2).HasDefaultValue(0m);
            e.HasOne(x => x.User).WithMany(u => u.Customers).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── Transaction ──
        builder.Entity<Transaction>(e =>
        {
            e.ToTable("transactions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.CustomerId);
            e.HasIndex(x => x.Date);
            e.Property(x => x.Type).HasMaxLength(30).IsRequired();
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.Property(x => x.BalanceAfter).HasPrecision(12, 2);
            e.Property(x => x.Quantity).HasPrecision(10, 3);
            e.Property(x => x.Rate).HasPrecision(8, 2);
            e.HasOne(x => x.Customer).WithMany(c => c.Transactions).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── MilkCollection ──
        builder.Entity<MilkCollection>(e =>
        {
            e.ToTable("milk_collections");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Date);
            e.HasIndex(x => new { x.CustomerId, x.Date, x.Shift }).IsUnique();
            e.Property(x => x.Shift).HasMaxLength(10).HasDefaultValue("morning");
            e.Property(x => x.Quantity).HasPrecision(10, 3);
            e.Property(x => x.Rate).HasPrecision(8, 2);
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.Property(x => x.Fat).HasPrecision(5, 2);
            e.Property(x => x.Snf).HasPrecision(5, 2);
            e.HasOne(x => x.Customer).WithMany(c => c.Collections).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── MilkDelivery ──
        builder.Entity<MilkDelivery>(e =>
        {
            e.ToTable("milk_deliveries");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Date);
            e.Property(x => x.Quantity).HasPrecision(10, 3);
            e.Property(x => x.Rate).HasPrecision(8, 2);
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.HasOne(x => x.Customer).WithMany(c => c.Deliveries).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── Staff ──
        builder.Entity<Staff>(e =>
        {
            e.ToTable("staff");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Mobile).HasMaxLength(15).IsRequired();
            e.Property(x => x.Role).HasMaxLength(30).HasDefaultValue("worker");
            e.Property(x => x.SalaryType).HasMaxLength(20).HasDefaultValue("monthly");
            e.Property(x => x.Salary).HasPrecision(10, 2);
            e.HasOne(x => x.User).WithMany(u => u.Staff).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── AttendanceRecord ──
        builder.Entity<AttendanceRecord>(e =>
        {
            e.ToTable("attendance");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Date);
            e.HasIndex(x => new { x.StaffId, x.Date, x.Shift }).IsUnique();
            e.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("present");
            e.Property(x => x.Shift).HasMaxLength(20).HasDefaultValue("full_day");
            e.HasOne(x => x.Staff).WithMany(s => s.Attendance).HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── SalaryRecord ──
        builder.Entity<SalaryRecord>(e =>
        {
            e.ToTable("salary_records");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.StaffId, x.Month, x.Year }).IsUnique();
            e.Property(x => x.BaseSalary).HasPrecision(10, 2);
            e.Property(x => x.AdvanceGiven).HasPrecision(10, 2);
            e.Property(x => x.Deductions).HasPrecision(10, 2);
            e.Property(x => x.Bonus).HasPrecision(10, 2);
            e.Property(x => x.TotalPayable).HasPrecision(10, 2);
            e.Property(x => x.AmountPaid).HasPrecision(10, 2);
            e.Property(x => x.RemainingAmount).HasPrecision(10, 2);
            e.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");
            e.HasOne(x => x.Staff).WithMany(s => s.SalaryRecords).HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── AdvancePayment ──
        builder.Entity<AdvancePayment>(e =>
        {
            e.ToTable("advance_payments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasPrecision(10, 2);
            e.HasOne(x => x.Staff).WithMany(s => s.AdvancePayments).HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── UserSettings ──
        builder.Entity<UserSettings>(e =>
        {
            e.ToTable("user_settings");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId).IsUnique();
            e.HasOne(x => x.User).WithOne(u => u.Settings).HasForeignKey<UserSettings>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── RefreshToken ──
        builder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Token).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        return await base.SaveChangesAsync(ct);
    }
}
