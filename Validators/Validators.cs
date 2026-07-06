using FluentValidation;
using MilkKhata.API.DTOs.Attendance;
using MilkKhata.API.DTOs.Auth;
using MilkKhata.API.DTOs.Collection;
using MilkKhata.API.DTOs.Customer;
using MilkKhata.API.DTOs.Delivery;
using MilkKhata.API.DTOs.Salary;
using MilkKhata.API.DTOs.Staff;
using MilkKhata.API.DTOs.Transaction;

namespace MilkKhata.API.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(x => x.Mobile).NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10-digit Indian mobile number.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(x => x.BusinessName).NotEmpty().MinimumLength(2).MaximumLength(150);
        RuleFor(x => x.BusinessType).NotEmpty()
            .Must(t => new[] { "vendor", "farm", "collection_center", "distributor" }.Contains(t))
            .WithMessage("Business type must be: vendor, farm, collection_center, or distributor.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Mobile).NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10-digit mobile number.");
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class VerifyOtpDtoValidator : AbstractValidator<VerifyOtpDto>
{
    public VerifyOtpDtoValidator()
    {
        RuleFor(x => x.Mobile).NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid mobile number.");
        RuleFor(x => x.Otp).NotEmpty().Length(6)
            .Matches(@"^\d{6}$").WithMessage("OTP must be 6 digits.");
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.Mobile).NotEmpty().Matches(@"^[6-9]\d{9}$");
        RuleFor(x => x.Otp).NotEmpty().Length(6).Matches(@"^\d{6}$");
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
    }
}

public class CreateCustomerDtoValidator : AbstractValidator<CreateCustomerDto>
{
    private static readonly string[] ValidMilkTypes = { "cow", "buffalo", "mixed" };

    public CreateCustomerDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(x => x.Mobile).NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10-digit mobile number.");
        RuleFor(x => x.MilkType).NotEmpty()
            .Must(t => ValidMilkTypes.Contains(t))
            .WithMessage("Milk type must be: cow, buffalo, or mixed.");
        RuleFor(x => x.RatePerLiter).GreaterThan(0).LessThanOrEqualTo(10000);
        RuleFor(x => x.Address).MaximumLength(500).When(x => x.Address != null);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes != null);
    }
}

public class CreateTransactionDtoValidator : AbstractValidator<CreateTransactionDto>
{
    private static readonly string[] ValidTypes =
        { "milk_given", "milk_received", "payment_received", "payment_given", "adjustment" };

    public CreateTransactionDtoValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Type).NotEmpty()
            .Must(t => ValidTypes.Contains(t))
            .WithMessage($"Type must be one of: {string.Join(", ", ValidTypes)}.");
        RuleFor(x => x.Amount).GreaterThan(0).LessThanOrEqualTo(10_000_000);
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(10_000)
            .When(x => x.Quantity.HasValue);
        RuleFor(x => x.Rate).GreaterThan(0).When(x => x.Rate.HasValue);
    }
}

public class CreateCollectionDtoValidator : AbstractValidator<CreateCollectionDto>
{
    public CreateCollectionDtoValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Shift).NotEmpty()
            .Must(s => s == "morning" || s == "evening")
            .WithMessage("Shift must be 'morning' or 'evening'.");
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(500);
        RuleFor(x => x.Rate).GreaterThan(0).LessThanOrEqualTo(10000);
        RuleFor(x => x.MilkType)
            .Must(t => new[] { "cow", "buffalo", "mixed" }.Contains(t))
            .WithMessage("Milk type must be: cow, buffalo, or mixed.");
        RuleFor(x => x.Fat).InclusiveBetween(0, 20).When(x => x.Fat.HasValue);
        RuleFor(x => x.Snf).InclusiveBetween(0, 15).When(x => x.Snf.HasValue);
    }
}

public class CreateDeliveryDtoValidator : AbstractValidator<CreateDeliveryDto>
{
    public CreateDeliveryDtoValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Shift)
            .Must(s => s == "morning" || s == "evening")
            .WithMessage("Shift must be 'morning' or 'evening'.");
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(500);
        RuleFor(x => x.Rate).GreaterThan(0).LessThanOrEqualTo(10000);
    }
}

public class CreateStaffDtoValidator : AbstractValidator<CreateStaffDto>
{
    private static readonly string[] ValidRoles =
        { "delivery_boy", "collection_boy", "driver", "worker", "manager" };
    private static readonly string[] ValidSalaryTypes =
        { "monthly", "daily", "per_liter" };

    public CreateStaffDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(x => x.Mobile).NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10-digit mobile number.");
        RuleFor(x => x.Role).NotEmpty()
            .Must(r => ValidRoles.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", ValidRoles)}.");
        RuleFor(x => x.SalaryType).NotEmpty()
            .Must(t => ValidSalaryTypes.Contains(t))
            .WithMessage($"Salary type must be one of: {string.Join(", ", ValidSalaryTypes)}.");
        RuleFor(x => x.Salary).GreaterThan(0).LessThanOrEqualTo(1_000_000);
    }
}

public class CreateAttendanceDtoValidator : AbstractValidator<CreateAttendanceDto>
{
    private static readonly string[] ValidStatuses =
        { "present", "absent", "half_day", "paid_leave" };
    private static readonly string[] ValidShifts =
        { "morning", "evening", "full_day" };

    public CreateAttendanceDtoValidator()
    {
        RuleFor(x => x.StaffId).NotEmpty();
        RuleFor(x => x.Status).NotEmpty()
            .Must(s => ValidStatuses.Contains(s))
            .WithMessage($"Status must be one of: {string.Join(", ", ValidStatuses)}.");
        RuleFor(x => x.Shift).NotEmpty()
            .Must(s => ValidShifts.Contains(s))
            .WithMessage($"Shift must be one of: {string.Join(", ", ValidShifts)}.");
    }
}

public class MarkSalaryPaidDtoValidator : AbstractValidator<MarkSalaryPaidDto>
{
    public MarkSalaryPaidDtoValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}

public class GiveAdvanceDtoValidator : AbstractValidator<GiveAdvanceDto>
{
    public GiveAdvanceDtoValidator()
    {
        RuleFor(x => x.StaffId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).LessThanOrEqualTo(1_000_000);
    }
}
