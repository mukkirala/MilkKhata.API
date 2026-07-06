namespace MilkKhata.API.Models.Entities;

// ─── Base Entity ───────────────────────────────────────────────────────────────
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ─── User ──────────────────────────────────────────────────────────────────────
public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string? BusinessAddress { get; set; }
    public string BusinessType { get; set; } = "vendor"; // vendor|farm|collection_center|distributor
    public string? ProfileImage { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; } = false;
    public string? Otp { get; set; }
    public DateTime? OtpExpiresAt { get; set; }

    // Navigation
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Staff> Staff { get; set; } = new List<Staff>();
    public UserSettings? Settings { get; set; }
}

// ─── Customer ──────────────────────────────────────────────────────────────────
public class Customer : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string MilkType { get; set; } = "cow"; // cow|buffalo|mixed
    public decimal RatePerLiter { get; set; }
    public decimal Balance { get; set; } = 0;
    public decimal TotalMilkGiven { get; set; } = 0;
    public decimal TotalMilkReceived { get; set; } = 0;
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<MilkCollection> Collections { get; set; } = new List<MilkCollection>();
    public ICollection<MilkDelivery> Deliveries { get; set; } = new List<MilkDelivery>();
}

// ─── Transaction ───────────────────────────────────────────────────────────────
public class Transaction : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CustomerId { get; set; }
    public string Type { get; set; } = string.Empty; // milk_given|milk_received|payment_received|payment_given|adjustment
    public decimal? Quantity { get; set; }
    public decimal? Rate { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Notes { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    // Navigation
    public User User { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

// ─── Milk Collection ───────────────────────────────────────────────────────────
public class MilkCollection : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Shift { get; set; } = "morning"; // morning|evening
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public string MilkType { get; set; } = "cow";
    public decimal? Fat { get; set; }
    public decimal? Snf { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

// ─── Milk Delivery ─────────────────────────────────────────────────────────────
public class MilkDelivery : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Shift { get; set; } = "morning";
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

// ─── Staff ─────────────────────────────────────────────────────────────────────
public class Staff : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Role { get; set; } = "worker"; // delivery_boy|collection_boy|driver|worker|manager
    public decimal Salary { get; set; }
    public string SalaryType { get; set; } = "monthly"; // monthly|daily|per_liter
    public DateOnly JoinDate { get; set; }
    public string? ProfileImage { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<AttendanceRecord> Attendance { get; set; } = new List<AttendanceRecord>();
    public ICollection<SalaryRecord> SalaryRecords { get; set; } = new List<SalaryRecord>();
    public ICollection<AdvancePayment> AdvancePayments { get; set; } = new List<AdvancePayment>();
}

// ─── Attendance Record ─────────────────────────────────────────────────────────
public class AttendanceRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid StaffId { get; set; }
    public DateOnly Date { get; set; }
    public string Status { get; set; } = "present"; // present|absent|half_day|paid_leave
    public string Shift { get; set; } = "full_day"; // morning|evening|full_day
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
}

// ─── Salary Record ─────────────────────────────────────────────────────────────
public class SalaryRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid StaffId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal BaseSalary { get; set; }
    public int DaysWorked { get; set; } = 0;
    public decimal AdvanceGiven { get; set; } = 0;
    public decimal Deductions { get; set; } = 0;
    public decimal Bonus { get; set; } = 0;
    public decimal TotalPayable { get; set; }
    public decimal AmountPaid { get; set; } = 0;
    public decimal RemainingAmount { get; set; }
    public string Status { get; set; } = "pending"; // pending|partial|paid
    public DateOnly? PaymentDate { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
}

// ─── Advance Payment ───────────────────────────────────────────────────────────
public class AdvancePayment : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid StaffId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
}

// ─── User Settings ─────────────────────────────────────────────────────────────
public class UserSettings : BaseEntity
{
    public Guid UserId { get; set; }
    public bool DarkMode { get; set; } = false;
    public string Language { get; set; } = "en";
    public bool NotificationsEnabled { get; set; } = true;
    public bool CollectionReminder { get; set; } = true;
    public bool PaymentReminder { get; set; } = true;
    public bool SalaryReminder { get; set; } = true;
    public TimeOnly ReminderTime { get; set; } = new TimeOnly(7, 0);
    public string DefaultMilkType { get; set; } = "cow";
    public string DefaultShift { get; set; } = "morning";
    public string Currency { get; set; } = "₹";

    // Navigation
    public User User { get; set; } = null!;
}

// ─── Refresh Token ─────────────────────────────────────────────────────────────
public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User User { get; set; } = null!;
}
