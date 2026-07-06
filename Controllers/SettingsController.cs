using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MilkKhata.API.Data;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Controllers;

public record UserSettingsDto(
    Guid Id,
    bool DarkMode,
    string Language,
    bool NotificationsEnabled,
    bool CollectionReminder,
    bool PaymentReminder,
    bool SalaryReminder,
    string ReminderTime,
    string DefaultMilkType,
    string DefaultShift,
    string Currency
);

public record UpdateSettingsDto(
    bool? DarkMode,
    string? Language,
    bool? NotificationsEnabled,
    bool? CollectionReminder,
    bool? PaymentReminder,
    bool? SalaryReminder,
    string? ReminderTime,
    string? DefaultMilkType,
    string? DefaultShift,
    string? Currency
);

[Route("api/settings")]
[Authorize]
public class SettingsController : ApiBaseController
{
    private readonly AppDbContext _ctx;
    public SettingsController(AppDbContext ctx) => _ctx = ctx;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var settings = await _ctx.UserSettings
            .FirstOrDefaultAsync(s => s.UserId == CurrentUserId, ct);
        if (settings == null)
        {
            settings = new UserSettings { UserId = CurrentUserId };
            _ctx.UserSettings.Add(settings);
            await _ctx.SaveChangesAsync(ct);
        }
        return Ok(new ApiResponse<UserSettingsDto>(true, MapSettings(settings)));
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] UpdateSettingsDto dto, CancellationToken ct)
    {
        var settings = await _ctx.UserSettings
            .FirstOrDefaultAsync(s => s.UserId == CurrentUserId, ct);
        if (settings == null)
        {
            settings = new UserSettings { UserId = CurrentUserId };
            _ctx.UserSettings.Add(settings);
        }
        if (dto.DarkMode.HasValue)             settings.DarkMode = dto.DarkMode.Value;
        if (dto.Language != null)              settings.Language = dto.Language;
        if (dto.NotificationsEnabled.HasValue) settings.NotificationsEnabled = dto.NotificationsEnabled.Value;
        if (dto.CollectionReminder.HasValue)   settings.CollectionReminder = dto.CollectionReminder.Value;
        if (dto.PaymentReminder.HasValue)      settings.PaymentReminder = dto.PaymentReminder.Value;
        if (dto.SalaryReminder.HasValue)       settings.SalaryReminder = dto.SalaryReminder.Value;
        if (dto.DefaultMilkType != null)       settings.DefaultMilkType = dto.DefaultMilkType;
        if (dto.DefaultShift != null)          settings.DefaultShift = dto.DefaultShift;
        if (dto.Currency != null)              settings.Currency = dto.Currency;
        if (dto.ReminderTime != null && TimeOnly.TryParse(dto.ReminderTime, out var t))
            settings.ReminderTime = t;
        await _ctx.SaveChangesAsync(ct);
        return Ok(new ApiResponse<UserSettingsDto>(true, MapSettings(settings)));
    }

    private static UserSettingsDto MapSettings(UserSettings s) => new(
        s.Id, s.DarkMode, s.Language,
        s.NotificationsEnabled, s.CollectionReminder,
        s.PaymentReminder, s.SalaryReminder,
        s.ReminderTime.ToString("HH:mm"),
        s.DefaultMilkType, s.DefaultShift, s.Currency);
}
