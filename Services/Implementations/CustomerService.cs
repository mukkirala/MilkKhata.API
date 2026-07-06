using MilkKhata.API.Data.Interfaces;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Customer;
using MilkKhata.API.DTOs.Transaction;
using MilkKhata.API.Models.Entities;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<PaginatedResponse<CustomerDto>>> GetAllAsync(
        Guid userId, int page, int pageSize, string? search, CancellationToken ct = default)
    {
        var (items, total) = await _uow.Customers.GetPagedAsync(userId, search, page, pageSize, ct);
        var dtos = items.Select(MapCustomer).ToList();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return new ApiResponse<PaginatedResponse<CustomerDto>>(
            true, new PaginatedResponse<CustomerDto>(dtos, total, page, pageSize, totalPages));
    }

    public async Task<ApiResponse<CustomerDto>> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(id, userId, ct);
        return customer == null
            ? new ApiResponse<CustomerDto>(false, null, "Customer not found.")
            : new ApiResponse<CustomerDto>(true, MapCustomer(customer));
    }

    public async Task<ApiResponse<CustomerDto>> CreateAsync(Guid userId, CreateCustomerDto dto, CancellationToken ct = default)
    {
        var customer = new Customer
        {
            UserId = userId,
            Name = dto.Name,
            Mobile = dto.Mobile,
            Address = dto.Address,
            MilkType = dto.MilkType,
            RatePerLiter = dto.RatePerLiter,
            Notes = dto.Notes,
        };
        await _uow.Customers.AddAsync(customer, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<CustomerDto>(true, MapCustomer(customer));
    }

    public async Task<ApiResponse<CustomerDto>> UpdateAsync(Guid id, Guid userId, UpdateCustomerDto dto, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(id, userId, ct);
        if (customer == null) return new ApiResponse<CustomerDto>(false, null, "Customer not found.");
        if (dto.Name != null) customer.Name = dto.Name;
        if (dto.Mobile != null) customer.Mobile = dto.Mobile;
        if (dto.Address != null) customer.Address = dto.Address;
        if (dto.MilkType != null) customer.MilkType = dto.MilkType;
        if (dto.RatePerLiter.HasValue) customer.RatePerLiter = dto.RatePerLiter.Value;
        if (dto.Notes != null) customer.Notes = dto.Notes;
        if (dto.IsActive.HasValue) customer.IsActive = dto.IsActive.Value;
        await _uow.Customers.UpdateAsync(customer, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<CustomerDto>(true, MapCustomer(customer));
    }

    public async Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(id, userId, ct);
        if (customer == null) return new ApiResponse<MessageDto>(false, null, "Customer not found.");
        await _uow.Customers.DeleteAsync(customer, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Customer deleted successfully."));
    }

    public async Task<ApiResponse<PaginatedResponse<TransactionDto>>> GetTransactionsAsync(
        Guid customerId, Guid userId, DateOnly? from, DateOnly? to,
        int page, int pageSize, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(customerId, userId, ct);
        if (customer == null)
            return new ApiResponse<PaginatedResponse<TransactionDto>>(false, null, "Customer not found.");
        var (items, total) = await _uow.Transactions.GetByCustomerPagedAsync(customerId, userId, from, to, page, pageSize, ct);
        var dtos = items.Select(MapTransaction).ToList();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return new ApiResponse<PaginatedResponse<TransactionDto>>(
            true, new PaginatedResponse<TransactionDto>(dtos, total, page, pageSize, totalPages));
    }

    private static CustomerDto MapCustomer(Customer c) => new(
        c.Id, c.Name, c.Mobile, c.Address, c.MilkType,
        c.RatePerLiter, c.Balance, c.TotalMilkGiven,
        c.TotalMilkReceived, c.Notes, c.IsActive, c.CreatedAt, c.UpdatedAt);

    private static TransactionDto MapTransaction(Transaction t) => new(
        t.Id, t.CustomerId, t.Customer?.Name ?? string.Empty,
        t.Type, t.Quantity, t.Rate, t.Amount, t.BalanceAfter,
        t.Notes, t.Date, t.CreatedAt);
}

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _uow;

    public TransactionService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<TransactionDto>> CreateAsync(Guid userId, CreateTransactionDto dto, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAndUserAsync(dto.CustomerId, userId, ct);
        if (customer == null) return new ApiResponse<TransactionDto>(false, null, "Customer not found.");

        await _uow.BeginTransactionAsync(ct);
        try
        {
            decimal balanceDelta = dto.Type switch
            {
                "milk_given"        => dto.Amount,
                "payment_given"     => dto.Amount,
                "milk_received"     => -dto.Amount,
                "payment_received"  => -dto.Amount,
                "adjustment"        => dto.Amount,
                _                   => 0
            };
            customer.Balance += balanceDelta;
            if (dto.Type == "milk_given" && dto.Quantity.HasValue)
                customer.TotalMilkGiven += dto.Quantity.Value;
            if (dto.Type == "milk_received" && dto.Quantity.HasValue)
                customer.TotalMilkReceived += dto.Quantity.Value;

            var transaction = new Transaction
            {
                UserId = userId,
                CustomerId = dto.CustomerId,
                Type = dto.Type,
                Quantity = dto.Quantity,
                Rate = dto.Rate,
                Amount = dto.Amount,
                BalanceAfter = customer.Balance,
                Notes = dto.Notes,
                Date = dto.Date ?? DateOnly.FromDateTime(DateTime.Today),
            };

            await _uow.Transactions.AddAsync(transaction, ct);
            await _uow.Customers.UpdateAsync(customer, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitAsync(ct);

            transaction.Customer = customer;
            return new ApiResponse<TransactionDto>(true, MapTransaction(transaction));
        }
        catch (Exception ex)
        {
            await _uow.RollbackAsync(ct);
            return new ApiResponse<TransactionDto>(false, null, $"Transaction failed: {ex.Message}");
        }
    }

    public async Task<ApiResponse<TransactionDto>> UpdateAsync(Guid id, Guid userId, UpdateTransactionDto dto, CancellationToken ct = default)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(id, ct);
        if (transaction == null || transaction.UserId != userId)
            return new ApiResponse<TransactionDto>(false, null, "Transaction not found.");
        if (dto.Notes != null) transaction.Notes = dto.Notes;
        if (dto.Date.HasValue) transaction.Date = dto.Date.Value;
        await _uow.Transactions.UpdateAsync(transaction, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<TransactionDto>(true, MapTransaction(transaction));
    }

    public async Task<ApiResponse<MessageDto>> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(id, ct);
        if (transaction == null || transaction.UserId != userId)
            return new ApiResponse<MessageDto>(false, null, "Transaction not found.");
        var customer = await _uow.Customers.GetByIdAsync(transaction.CustomerId, ct);
        if (customer != null)
        {
            decimal reverseDelta = transaction.Type switch
            {
                "milk_given"        => -transaction.Amount,
                "payment_given"     => -transaction.Amount,
                "milk_received"     => transaction.Amount,
                "payment_received"  => transaction.Amount,
                _                   => 0
            };
            customer.Balance += reverseDelta;
            await _uow.Customers.UpdateAsync(customer, ct);
        }
        await _uow.Transactions.DeleteAsync(transaction, ct);
        await _uow.SaveChangesAsync(ct);
        return new ApiResponse<MessageDto>(true, new MessageDto("Transaction deleted successfully."));
    }

    private static TransactionDto MapTransaction(Transaction t) => new(
        t.Id, t.CustomerId, t.Customer?.Name ?? string.Empty,
        t.Type, t.Quantity, t.Rate, t.Amount, t.BalanceAfter,
        t.Notes, t.Date, t.CreatedAt);
}
