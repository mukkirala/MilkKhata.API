using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilkKhata.API.DTOs.Attendance;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Report;
using MilkKhata.API.DTOs.Salary;
using MilkKhata.API.DTOs.Staff;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Controllers;

// ─── Staff ─────────────────────────────────────────────────────────────────────
[Route("api/staff")]
[Authorize]
public class StaffController : ApiBaseController
{
    private readonly IStaffService _staffService;
    public StaffController(IStaffService staffService) => _staffService = staffService;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _staffService.GetAllAsync(CurrentUserId, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _staffService.GetByIdAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStaffDto dto, CancellationToken ct)
    {
        var result = await _staffService.CreateAsync(CurrentUserId, dto, ct);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffDto dto, CancellationToken ct)
    {
        var result = await _staffService.UpdateAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _staffService.DeleteAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}

// ─── Attendance ────────────────────────────────────────────────────────────────
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ApiBaseController
{
    private readonly IAttendanceService _attendanceService;
    public AttendanceController(IAttendanceService attendanceService) => _attendanceService = attendanceService;

    [HttpGet("staff/{staffId:guid}")]
    public async Task<IActionResult> GetByStaff(
        Guid staffId, [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
        => Ok(await _attendanceService.GetByStaffMonthAsync(staffId, month, year, ct));

    [HttpGet("date/{date}")]
    public async Task<IActionResult> GetByDate(string date, CancellationToken ct)
        => Ok(await _attendanceService.GetByDateAsync(CurrentUserId, DateOnly.Parse(date), ct));

    [HttpPost]
    public async Task<IActionResult> Mark([FromBody] CreateAttendanceDto dto, CancellationToken ct)
    {
        var result = await _attendanceService.MarkAsync(CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkMark([FromBody] BulkAttendanceDto dto, CancellationToken ct)
    {
        var result = await _attendanceService.BulkMarkAsync(CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("staff/{staffId:guid}/monthly-report")]
    public async Task<IActionResult> GetMonthlyReport(
        Guid staffId, [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
    {
        var result = await _attendanceService.GetMonthlyReportAsync(staffId, month, year, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}

// ─── Salaries ──────────────────────────────────────────────────────────────────
[Route("api/salaries")]
[Authorize]
public class SalariesController : ApiBaseController
{
    private readonly ISalaryService _salaryService;
    public SalariesController(ISalaryService salaryService) => _salaryService = salaryService;

    [HttpGet]
    public async Task<IActionResult> GetByMonthYear(
        [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
        => Ok(await _salaryService.GetByMonthYearAsync(CurrentUserId, month, year, ct));

    [HttpGet("staff/{staffId:guid}")]
    public async Task<IActionResult> GetByStaff(Guid staffId, CancellationToken ct)
        => Ok(await _salaryService.GetByStaffAsync(staffId, ct));

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateSalaryDto dto, CancellationToken ct)
        => Ok(await _salaryService.GenerateAsync(CurrentUserId, dto.Month, dto.Year, ct));

    [HttpPatch("{id:guid}/pay")]
    public async Task<IActionResult> MarkPaid(Guid id, [FromBody] MarkSalaryPaidDto dto, CancellationToken ct)
    {
        var result = await _salaryService.MarkPaidAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    // [HttpPost("advance")]
    // public async Task<IActionResult> GiveAdvance([FromBody] GiveAdvanceDto dto, CancellationToken ct)
    // {
    //     var result = await _salaryService.GiveAdvanceAsync(CurrentUserId, dto, ct);
    //     return result.Success ? StatusCode(201, result) : BadRequest(result);
    // }

//     [HttpGet("advance/staff/{staffId:guid}")]
//     public async Task<IActionResult> GetAdvances(Guid staffId, CancellationToken ct)
//         => Ok(await _salaryService.GetAdvancesAsync(staffId, ct));
}

// ─── Reports ───────────────────────────────────────────────────────────────────
[Route("api/reports")]
[Authorize]
public class ReportsController : ApiBaseController
{
    private readonly IReportService _reportService;
    public ReportsController(IReportService reportService) => _reportService = reportService;

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
        => Ok(await _reportService.GetDashboardAsync(CurrentUserId, ct));

    [HttpGet("daily/{date}")]
    public async Task<IActionResult> GetDaily(string date, CancellationToken ct)
        => Ok(await _reportService.GetDailyReportAsync(CurrentUserId, DateOnly.Parse(date), ct));

    [HttpGet("weekly")]
    public async Task<IActionResult> GetWeekly(
        [FromQuery] string from, [FromQuery] string to, CancellationToken ct)
        => Ok(await _reportService.GetWeeklyReportAsync(CurrentUserId, DateOnly.Parse(from), DateOnly.Parse(to), ct));

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly(
        [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
        => Ok(await _reportService.GetMonthlyReportAsync(CurrentUserId, month, year, ct));

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetCustomerReport(
        Guid customerId, [FromQuery] string from, [FromQuery] string to, CancellationToken ct)
    {
        var result = await _reportService.GetCustomerReportAsync(
            customerId, CurrentUserId, DateOnly.Parse(from), DateOnly.Parse(to), ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}

// Helper DTO
public record GenerateSalaryDto(int Month, int Year);
