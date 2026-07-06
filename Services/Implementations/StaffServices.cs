using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.DTOs.Attendance;
using MilkKhata.API.DTOs.Collection;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Delivery;
using MilkKhata.API.DTOs.Salary;
using MilkKhata.API.DTOs.Staff;
using MilkKhata.API.Models.Entities;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Services.Implementations;

public class CollectionService : ICollectionService
{
    private readonly IUnitOfWork _uow;
    public CollectionService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<DailyCollectionDto>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default)
    {
        var entries = (await _uow.Collections.GetDailyAsync(userId, date, ct)).ToList();
        var morning = entries.Where(e => e.Shift == "morning").Select(MapEntry).ToList();
        var evening = entries.Where(e => e.Shift == "evening").Select(MapEntry).ToList();
        return new ApiResponse<DailyCollectionDto>(true, new DailyCollectionDto(
            date, morning, evening,
            morning.Sum(e => e.Quantity), evening.Sum(e => e.Quantity),
            entries.Sum(e => e.Quantity), entries.Sum(e => e.Amount)));
    }

    public async Task<ApiResponse<PaginatedResponse<CollectionEntryDto>>> GetHistoryAsync(
        Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default)
    {
        var f = from ?? DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
        var t2 = to ?? DateOnly.FromDateTime(DateTime.Today);
        var entries = (await _uow.Collections.GetByPeriodAsync(userId, f, t2, ct)).ToList();
        var total = entries.Count;
        var items = entries.Skip((page - 1) * pageSize).Take(pageSize).Select(MapEntry).ToList();
        return new ApiResponse<PaginatedResponse<CollectionEntryDto>>(
            true, new PaginatedResponse<CollectionEntryDto>(items, total, page, pageSize,
                (int)Math.Ceiling(total / (double)pageSize)));
    }

    public async Task<ApiResponse<CollectionEntryDto>> CreateAsync(Guid userId, CreateCollectionDto dto, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(dto.CustomerId, userId, ct);
        if (customer == null) return new ApiResponse<CollectionEntryDto>(false, null, "Customer not found.");
        var existing = await _uow.Collections.GetByCustomerDateShiftAsync(dto.CustomerId, dto.Date, dto.Shift, ct);
        if (existing != null)
            return new ApiResponse<CollectionEntryDto>(false, null, "Entry already exists for this customer, date, and shift.");
        var entry = new MilkCollection
        {
            UserId = userId, CustomerId = dto.CustomerId, Date = dto.Date,
            Shift = dto.Shift, Quantity = dto.Quantity, Rate = dto.Rate,
            Amount = dto.Quantity * dto.Rate, MilkType = dto.MilkType,
            Fat = dto.Fat, Snf = dto.Snf, Notes = dto.Notes, Customer = customer,
        };
        await _uow.Collections.AddAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<CollectionEntryDto>(true, MapEntry(entry));
    }

    public async Task<ApiResponse<List<CollectionEntryDto>>> BulkCreateAsync(Guid userId, List<CreateCollectionDto> dtos, CancellationToken ct = default)
    {
        var entries = new List<MilkCollection>();
        foreach (var dto in dtos)
        {
            var customer = await _uow.Customers.GetByIdAndUserAsync(dto.CustomerId, userId, ct);
            if (customer == null) continue;
            entries.Add(new MilkCollection
            {
                UserId = userId, CustomerId = dto.CustomerId, Date = dto.Date,
                Shift = dto.Shift, Quantity = dto.Quantity, Rate = dto.Rate,
                Amount = dto.Quantity * dto.Rate, MilkType = dto.MilkType,
                Fat = dto.Fat, Snf = dto.Snf, Notes = dto.Notes, Customer = customer,
            });
        }
        await _uow.Collections.BulkInsertAsync(entries, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<List<CollectionEntryDto>>(true, entries.Select(MapEntry).ToList());
    }

    public async Task<ApiResponse<CollectionEntryDto>> UpdateAsync(Guid id, Guid userId, UpdateCollectionDto dto, CancellationToken ct = default)
    {
        var entry = await _uow.Collections.GetByIdAsync(id, ct);
        if (entry == null || entry.UserId != userId)
            return new ApiResponse<CollectionEntryDto>(false, null, "Entry not found.");
        if (dto.Quantity.HasValue) { entry.Quantity = dto.Quantity.Value; entry.Amount = entry.Quantity * entry.Rate; }
        if (dto.Rate.HasValue) { entry.Rate = dto.Rate.Value; entry.Amount = entry.Quantity * entry.Rate; }
        if (dto.Fat.HasValue) entry.Fat = dto.Fat;
        if (dto.Snf.HasValue) entry.Snf = dto.Snf;
        if (dto.Notes != null) entry.Notes = dto.Notes;
        await _uow.Collections.UpdateAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<CollectionEntryDto>(true, MapEntry(entry));
    }

    public async Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var entry = await _uow.Collections.GetByIdAsync(id, ct);
        if (entry == null || entry.UserId != userId)
            return new ApiResponse<MessageDto>(false, null, "Entry not found.");
        await _uow.Collections.DeleteAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Entry deleted successfully."));
    }

    public async Task<ApiResponse<MonthlySummaryDto>> GetMonthlySummaryAsync(Guid userId, int month, int year, CancellationToken ct = default)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var entries = (await _uow.Collections.GetByPeriodAsync(userId, from, to, ct)).ToList();
        var daily = entries.GroupBy(e => e.Date).Select(g => new DailyBreakdownDto(
            g.Key,
            g.Where(e => e.Shift == "morning").Sum(e => e.Quantity),
            g.Where(e => e.Shift == "evening").Sum(e => e.Quantity),
            g.Sum(e => e.Quantity), g.Sum(e => e.Amount))).OrderBy(d => d.Date).ToList();
        return new ApiResponse<MonthlySummaryDto>(true, new MonthlySummaryDto(
            month, year, entries.Sum(e => e.Quantity), entries.Sum(e => e.Amount), daily));
    }

    private static CollectionEntryDto MapEntry(MilkCollection e) => new(
        e.Id, e.CustomerId, e.Customer?.Name ?? string.Empty,
        e.Date, e.Shift, e.Quantity, e.Rate, e.Amount,
        e.MilkType, e.Fat, e.Snf, e.Notes, e.CreatedAt);
}

public class DeliveryService : IDeliveryService
{
    private readonly IUnitOfWork _uow;
    public DeliveryService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<DailyDeliveryDto>> GetDailyAsync(Guid userId, DateOnly date, CancellationToken ct = default)
    {
        var entries = (await _uow.Deliveries.GetDailyAsync(userId, date, ct)).ToList();
        var morning = entries.Where(e => e.Shift == "morning").Select(MapEntry).ToList();
        var evening = entries.Where(e => e.Shift == "evening").Select(MapEntry).ToList();
        return new ApiResponse<DailyDeliveryDto>(true, new DailyDeliveryDto(
            date, morning, evening, entries.Sum(e => e.Quantity), entries.Sum(e => e.Amount)));
    }

    public async Task<ApiResponse<PaginatedResponse<DeliveryEntryDto>>> GetHistoryAsync(
        Guid userId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default)
    {
        var f = from ?? DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
        var t2 = to ?? DateOnly.FromDateTime(DateTime.Today);
        var entries = (await _uow.Deliveries.GetByPeriodAsync(userId, f, t2, ct)).ToList();
        var total = entries.Count;
        var items = entries.Skip((page - 1) * pageSize).Take(pageSize).Select(MapEntry).ToList();
        return new ApiResponse<PaginatedResponse<DeliveryEntryDto>>(
            true, new PaginatedResponse<DeliveryEntryDto>(items, total, page, pageSize,
                (int)Math.Ceiling(total / (double)pageSize)));
    }

    public async Task<ApiResponse<DeliveryEntryDto>> CreateAsync(Guid userId, CreateDeliveryDto dto, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(dto.CustomerId, userId, ct);
        if (customer == null) return new ApiResponse<DeliveryEntryDto>(false, null, "Customer not found.");
        var entry = new MilkDelivery
        {
            UserId = userId, CustomerId = dto.CustomerId, Date = dto.Date,
            Shift = dto.Shift, Quantity = dto.Quantity, Rate = dto.Rate,
            Amount = dto.Quantity * dto.Rate, Notes = dto.Notes, Customer = customer,
        };
        await _uow.Deliveries.AddAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<DeliveryEntryDto>(true, MapEntry(entry));
    }

    public async Task<ApiResponse<DeliveryEntryDto>> UpdateAsync(Guid id, Guid userId, UpdateCollectionDto dto, CancellationToken ct = default)
    {
        var entry = await _uow.Deliveries.GetByIdAsync(id, ct);
        if (entry == null || entry.UserId != userId)
            return new ApiResponse<DeliveryEntryDto>(false, null, "Entry not found.");
        if (dto.Quantity.HasValue) { entry.Quantity = dto.Quantity.Value; entry.Amount = entry.Quantity * entry.Rate; }
        if (dto.Rate.HasValue) { entry.Rate = dto.Rate.Value; entry.Amount = entry.Quantity * entry.Rate; }
        if (dto.Notes != null) entry.Notes = dto.Notes;
        await _uow.Deliveries.UpdateAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<DeliveryEntryDto>(true, MapEntry(entry));
    }

    public async Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var entry = await _uow.Deliveries.GetByIdAsync(id, ct);
        if (entry == null || entry.UserId != userId)
            return new ApiResponse<MessageDto>(false, null, "Entry not found.");
        await _uow.Deliveries.DeleteAsync(entry, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Delivery entry deleted."));
    }

    private static DeliveryEntryDto MapEntry(MilkDelivery e) => new(
        e.Id, e.CustomerId, e.Customer?.Name ?? string.Empty,
        e.Date, e.Shift, e.Quantity, e.Rate, e.Amount, e.Notes, e.CreatedAt);
}

public class StaffService : IStaffService
{
    private readonly IUnitOfWork _uow;
    public StaffService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<StaffDto>>> GetAllAsync(Guid userId, CancellationToken ct = default)
    {
        var staff = await _uow.Staff.GetAllByUserAsync(userId, ct);
        return new ApiResponse<List<StaffDto>>(true, staff.Select(MapStaff).ToList());
    }

    public async Task<ApiResponse<StaffDto>> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var staff = await _uow.Staff.GetByIdAndUserAsync(id, userId, ct);
        return staff == null
            ? new ApiResponse<StaffDto>(false, null, "Staff not found.")
            : new ApiResponse<StaffDto>(true, MapStaff(staff));
    }

    public async Task<ApiResponse<StaffDto>> CreateAsync(Guid userId, CreateStaffDto dto, CancellationToken ct = default)
    {
        var staff = new Staff
        {
            UserId = userId, Name = dto.Name, Mobile = dto.Mobile,
            Address = dto.Address, Role = dto.Role, Salary = dto.Salary,
            SalaryType = dto.SalaryType, JoinDate = dto.JoinDate, Notes = dto.Notes,
        };
        await _uow.Staff.AddAsync(staff, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<StaffDto>(true, MapStaff(staff));
    }

    public async Task<ApiResponse<StaffDto>> UpdateAsync(Guid id, Guid userId, UpdateStaffDto dto, CancellationToken ct = default)
    {
        var staff = await _uow.Staff.GetByIdAndUserAsync(id, userId, ct);
        if (staff == null) return new ApiResponse<StaffDto>(false, null, "Staff not found.");
        if (dto.Name != null) staff.Name = dto.Name;
        if (dto.Mobile != null) staff.Mobile = dto.Mobile;
        if (dto.Address != null) staff.Address = dto.Address;
        if (dto.Role != null) staff.Role = dto.Role;
        if (dto.Salary.HasValue) staff.Salary = dto.Salary.Value;
        if (dto.SalaryType != null) staff.SalaryType = dto.SalaryType;
        if (dto.Notes != null) staff.Notes = dto.Notes;
        if (dto.IsActive.HasValue) staff.IsActive = dto.IsActive.Value;
        await _uow.Staff.UpdateAsync(staff, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<StaffDto>(true, MapStaff(staff));
    }

    public async Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var staff = await _uow.Staff.GetByIdAndUserAsync(id, userId, ct);
        if (staff == null) return new ApiResponse<MessageDto>(false, null, "Staff not found.");
        staff.IsActive = false;
        await _uow.Staff.UpdateAsync(staff, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Staff removed successfully."));
    }

    private static StaffDto MapStaff(Staff s) => new(
        s.Id, s.Name, s.Mobile, s.Address, s.Role,
        s.Salary, s.SalaryType, s.JoinDate, s.Notes, s.IsActive, s.CreatedAt, s.UpdatedAt);
}

public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _uow;
    public AttendanceService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<AttendanceRecordDto>>> GetByStaffMonthAsync(
        Guid staffId, int month, int year, CancellationToken ct = default)
    {
        var records = await _uow.Attendance.GetByStaffMonthAsync(staffId, month, year, ct);
        return new ApiResponse<List<AttendanceRecordDto>>(true, records.Select(MapRecord).ToList());
    }

    public async Task<ApiResponse<List<AttendanceRecordDto>>> GetByDateAsync(
        Guid userId, DateOnly date, CancellationToken ct = default)
    {
        var records = await _uow.Attendance.GetByDateAsync(userId, date, ct);
        return new ApiResponse<List<AttendanceRecordDto>>(true, records.Select(MapRecord).ToList());
    }

    public async Task<ApiResponse<AttendanceRecordDto>> MarkAsync(
        Guid userId, CreateAttendanceDto dto, CancellationToken ct = default)
    {
        var existing = await _uow.Attendance.GetByStaffDateShiftAsync(dto.StaffId, dto.Date, dto.Shift, ct);
        AttendanceRecord record;
        if (existing != null)
        {
            existing.Status = dto.Status;
            existing.Notes = dto.Notes;
            await _uow.Attendance.UpdateAsync(existing, ct);
            record = existing;
        }
        else
        {
            var staff = await _uow.Staff.GetByIdAsync(dto.StaffId, ct);
            record = new AttendanceRecord
            {
                UserId = userId, StaffId = dto.StaffId,
                Date = dto.Date, Status = dto.Status, Shift = dto.Shift, Notes = dto.Notes,
                Staff = staff!,
            };
            await _uow.Attendance.AddAsync(record, ct);
        }
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<AttendanceRecordDto>(true, MapRecord(record));
    }

    public async Task<ApiResponse<List<AttendanceRecordDto>>> BulkMarkAsync(
        Guid userId, BulkAttendanceDto dto, CancellationToken ct = default)
    {
        var records = dto.Records.Select(d => new AttendanceRecord
        {
            UserId = userId, StaffId = d.StaffId,
            Date = d.Date, Status = d.Status, Shift = d.Shift, Notes = d.Notes,
        }).ToList();
        await _uow.Attendance.BulkUpsertAsync(records, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<List<AttendanceRecordDto>>(true, records.Select(MapRecord).ToList());
    }

    public async Task<ApiResponse<MonthlyAttendanceSummaryDto>> GetMonthlyReportAsync(
        Guid staffId, int month, int year, CancellationToken ct = default)
    {
        var staff = await _uow.Staff.GetByIdAsync(staffId, ct);
        if (staff == null)
            return new ApiResponse<MonthlyAttendanceSummaryDto>(false, null, "Staff not found.");
        var records = (await _uow.Attendance.GetByStaffMonthAsync(staffId, month, year, ct)).ToList();
        var present   = records.Count(r => r.Status == "present");
        var absent    = records.Count(r => r.Status == "absent");
        var halfDay   = records.Count(r => r.Status == "half_day");
        var paidLeave = records.Count(r => r.Status == "paid_leave");
        var total     = present + halfDay + paidLeave;
        var days      = DateTime.DaysInMonth(year, month);
        var pct       = days > 0 ? Math.Round((decimal)total / days * 100, 1) : 0;
        return new ApiResponse<MonthlyAttendanceSummaryDto>(true, new MonthlyAttendanceSummaryDto(
            staffId, staff.Name, month, year, present, absent, halfDay, paidLeave, total, pct));
    }

    private static AttendanceRecordDto MapRecord(AttendanceRecord r) => new(
        r.Id, r.StaffId, r.Staff?.Name ?? string.Empty,
        r.Date, r.Status, r.Shift, r.Notes, r.CreatedAt);
}

public class SalaryService : ISalaryService
{
    private readonly IUnitOfWork _uow;
    public SalaryService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<SalaryRecordDto>>> GetByMonthYearAsync(
        Guid userId, int month, int year, CancellationToken ct = default)
    {
        var records = await _uow.Salaries.GetByMonthYearAsync(userId, month, year, ct);
        return new ApiResponse<List<SalaryRecordDto>>(true, records.Select(MapSalary).ToList());
    }

    public async Task<ApiResponse<List<SalaryRecordDto>>> GetByStaffAsync(
        Guid staffId, CancellationToken ct = default)
    {
        var records = await _uow.Salaries.GetByStaffAsync(staffId, ct);
        return new ApiResponse<List<SalaryRecordDto>>(true, records.Select(MapSalary).ToList());
    }

    public async Task<ApiResponse<List<SalaryRecordDto>>> GenerateAsync(
        Guid userId, int month, int year, CancellationToken ct = default)
    {
        var allStaff = await _uow.Staff.GetAllByUserAsync(userId, ct);
        var generated = new List<SalaryRecord>();
        foreach (var staff in allStaff)
        {
            var existing = await _uow.Salaries.GetByStaffMonthYearAsync(staff.Id, month, year, ct);
            if (existing != null) { generated.Add(existing); continue; }
            var attendance = (await _uow.Attendance.GetByStaffMonthAsync(staff.Id, month, year, ct)).ToList();
            var daysWorked = attendance.Count(a => a.Status is "present" or "paid_leave")
                           + attendance.Count(a => a.Status == "half_day") / 2;
            var daysInMonth = DateTime.DaysInMonth(year, month);
            var advance = await _uow.Salaries.GetTotalAdvanceByStaffAsync(staff.Id, month, year, ct);
            decimal total = staff.SalaryType == "monthly"
                ? Math.Round(staff.Salary / daysInMonth * daysWorked, 2)
                : Math.Round(staff.Salary * daysWorked, 2);
            var record = new SalaryRecord
            {
                UserId = userId, StaffId = staff.Id, Month = month, Year = year,
                BaseSalary = staff.Salary, DaysWorked = daysWorked, AdvanceGiven = advance,
                TotalPayable = Math.Max(0, total - advance),
                RemainingAmount = Math.Max(0, total - advance), Staff = staff,
            };
            await _uow.Salaries.AddAsync(record, ct);
            generated.Add(record);
        }
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<List<SalaryRecordDto>>(true, generated.Select(MapSalary).ToList());
    }

    public async Task<ApiResponse<SalaryRecordDto>> MarkPaidAsync(
        Guid id, Guid userId, MarkSalaryPaidDto dto, CancellationToken ct = default)
    {
        var record = await _uow.Salaries.GetByIdAsync(id, ct);
        if (record == null || record.UserId != userId)
            return new ApiResponse<SalaryRecordDto>(false, null, "Record not found.");
        record.AmountPaid += dto.Amount;
        record.RemainingAmount = Math.Max(0, record.TotalPayable - record.AmountPaid);
        record.Status = record.RemainingAmount <= 0 ? "paid" : "partial";
        record.PaymentDate = DateOnly.FromDateTime(DateTime.Today);
        record.Notes = dto.Notes;
        await _uow.Salaries.UpdateAsync(record, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<SalaryRecordDto>(true, MapSalary(record));
    }

    // public async Task<ApiResponse<AdvancePaymentDto>> GiveAdvanceAsync(
    //     Guid userId, GiveAdvanceDto dto, CancellationToken ct = default)
    // {
    //     var staff = await _uow.Staff.GetByIdAsync(dto.StaffId, ct);
    //     if (staff == null) return new ApiResponse<AdvancePaymentDto>(false, null, "Staff not found.");
    //     var advance = new AdvancePayment
    //     {
    //         UserId = userId, StaffId = dto.StaffId,
    //         Amount = dto.Amount, Date = dto.Date, Notes = dto.Notes, Staff = staff,
    //     };
    //     await _uow.AdvancePayments.AddAsync(advance, ct);
    //     await _uow.SaveChangesAsync(ct);
    //     return new ApiResponse<AdvancePaymentDto>(true, new AdvancePaymentDto(
    //         advance.Id, advance.StaffId, staff.Name,
    //         advance.Amount, advance.Date, advance.Notes, advance.CreatedAt));
    // }

    // public async Task<ApiResponse<List<AdvancePaymentDto>>> GetAdvancesAsync(
    //     Guid staffId, CancellationToken ct = default)
    // {
    //     var advances = (await _uow.AdvancePayments.GetAllAsync(ct))
    //         .Where(a => a.StaffId == staffId)
    //         .OrderByDescending(a => a.Date)
    //         .Select(a => new AdvancePaymentDto(
    //             a.Id, a.StaffId, a.Staff?.Name ?? string.Empty,
    //             a.Amount, a.Date, a.Notes, a.CreatedAt))
    //         .ToList();
    //     return new ApiResponse<List<AdvancePaymentDto>>(true, advances);
    // }

    private static SalaryRecordDto MapSalary(SalaryRecord s) => new(
        s.Id, s.StaffId, s.Staff?.Name ?? string.Empty, s.Month, s.Year,
        s.BaseSalary, s.DaysWorked, s.AdvanceGiven, s.Deductions, s.Bonus,
        s.TotalPayable, s.AmountPaid, s.RemainingAmount, s.Status,
        s.PaymentDate, s.Notes, s.CreatedAt);
}
