using AutoMapper;
using MilkKhata.API.DTOs.Attendance;
using MilkKhata.API.DTOs.Auth;
using MilkKhata.API.DTOs.Collection;
using MilkKhata.API.DTOs.Customer;
using MilkKhata.API.DTOs.Delivery;
using MilkKhata.API.DTOs.Salary;
using MilkKhata.API.DTOs.Staff;
using MilkKhata.API.DTOs.Transaction;
using MilkKhata.API.Models.Entities;

namespace MilkKhata.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ConstructUsing(u => new UserDto(
                u.Id, u.Name, u.Mobile, u.Email,
                u.BusinessName, u.BusinessAddress,
                u.BusinessType, u.ProfileImage, u.CreatedAt));

        CreateMap<Customer, CustomerDto>()
            .ConstructUsing(c => new CustomerDto(
                c.Id, c.Name, c.Mobile, c.Address, c.MilkType,
                c.RatePerLiter, c.Balance, c.TotalMilkGiven,
                c.TotalMilkReceived, c.Notes, c.IsActive,
                c.CreatedAt, c.UpdatedAt));

        CreateMap<Customer, CustomerSummaryDto>()
            .ConstructUsing(c => new CustomerSummaryDto(
                c.Id, c.Name, c.Mobile, c.MilkType,
                c.RatePerLiter, c.Balance, c.IsActive));

        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Transaction, TransactionDto>()
            .ConstructUsing(t => new TransactionDto(
                t.Id, t.CustomerId,
                t.Customer != null ? t.Customer.Name : string.Empty,
                t.Type, t.Quantity, t.Rate, t.Amount,
                t.BalanceAfter, t.Notes, t.Date, t.CreatedAt));

        CreateMap<MilkCollection, CollectionEntryDto>()
            .ConstructUsing(c => new CollectionEntryDto(
                c.Id, c.CustomerId,
                c.Customer != null ? c.Customer.Name : string.Empty,
                c.Date, c.Shift, c.Quantity, c.Rate, c.Amount,
                c.MilkType, c.Fat, c.Snf, c.Notes, c.CreatedAt));

        CreateMap<CreateCollectionDto, MilkCollection>()
            .ForMember(dest => dest.Amount,
                opt => opt.MapFrom(src => src.Quantity * src.Rate));

        CreateMap<MilkDelivery, DeliveryEntryDto>()
            .ConstructUsing(d => new DeliveryEntryDto(
                d.Id, d.CustomerId,
                d.Customer != null ? d.Customer.Name : string.Empty,
                d.Date, d.Shift, d.Quantity, d.Rate, d.Amount,
                d.Notes, d.CreatedAt));

        CreateMap<CreateDeliveryDto, MilkDelivery>()
            .ForMember(dest => dest.Amount,
                opt => opt.MapFrom(src => src.Quantity * src.Rate));

        CreateMap<Staff, StaffDto>()
            .ConstructUsing(s => new StaffDto(
                s.Id, s.Name, s.Mobile, s.Address, s.Role,
                s.Salary, s.SalaryType, s.JoinDate,
                s.Notes, s.IsActive, s.CreatedAt, s.UpdatedAt));

        CreateMap<CreateStaffDto, Staff>();
        CreateMap<UpdateStaffDto, Staff>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<AttendanceRecord, AttendanceRecordDto>()
            .ConstructUsing(a => new AttendanceRecordDto(
                a.Id, a.StaffId,
                a.Staff != null ? a.Staff.Name : string.Empty,
                a.Date, a.Status, a.Shift, a.Notes, a.CreatedAt));

        CreateMap<CreateAttendanceDto, AttendanceRecord>();

        CreateMap<SalaryRecord, SalaryRecordDto>()
            .ConstructUsing(s => new SalaryRecordDto(
                s.Id, s.StaffId,
                s.Staff != null ? s.Staff.Name : string.Empty,
                s.Month, s.Year, s.BaseSalary, s.DaysWorked,
                s.AdvanceGiven, s.Deductions, s.Bonus,
                s.TotalPayable, s.AmountPaid, s.RemainingAmount,
                s.Status, s.PaymentDate, s.Notes, s.CreatedAt));

        CreateMap<AdvancePayment, AdvancePaymentDto>()
            .ConstructUsing(a => new AdvancePaymentDto(
                a.Id, a.StaffId,
                a.Staff != null ? a.Staff.Name : string.Empty,
                a.Amount, a.Date, a.Notes, a.CreatedAt));
    }
}
