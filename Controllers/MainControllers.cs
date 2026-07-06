using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilkKhata.API.DTOs.Auth;
using MilkKhata.API.DTOs.Collection;
using MilkKhata.API.DTOs.Common;
using MilkKhata.API.DTOs.Customer;
using MilkKhata.API.DTOs.Delivery;
using MilkKhata.API.DTOs.Transaction;
using MilkKhata.API.Services.Interfaces;

namespace MilkKhata.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiBaseController : ControllerBase
{
    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}

// ─── Auth ──────────────────────────────────────────────────────────────────────
[Route("api/auth")]
public class AuthController : ApiBaseController
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto, CancellationToken ct)
    {
        var result = await _authService.VerifyOtpAsync(dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(dto, ct);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto, CancellationToken ct)
        => Ok(await _authService.ForgotPasswordAsync(dto.Mobile, ct));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto, CancellationToken ct)
    {
        var result = await _authService.ResetPasswordAsync(dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var result = await _authService.GetProfileAsync(CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto, CancellationToken ct)
    {
        var result = await _authService.UpdateProfileAsync(CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
        => Ok(new ApiResponse<MessageDto>(true, new MessageDto("Logged out successfully.")));
}

// ─── Customers ─────────────────────────────────────────────────────────────────
[Route("api/customers")]
[Authorize]
public class CustomersController : ApiBaseController
{
    private readonly ICustomerService _customerService;
    public CustomersController(ICustomerService customerService) => _customerService = customerService;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
        => Ok(await _customerService.GetAllAsync(CurrentUserId, page, pageSize, search, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _customerService.GetByIdAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto, CancellationToken ct)
    {
        var result = await _customerService.CreateAsync(CurrentUserId, dto, ct);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto, CancellationToken ct)
    {
        var result = await _customerService.UpdateAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _customerService.DeleteAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<IActionResult> GetTransactions(
        Guid id,
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30,
        CancellationToken ct = default)
    {
        var fromDate = from != null ? DateOnly.Parse(from) : (DateOnly?)null;
        var toDate   = to   != null ? DateOnly.Parse(to)   : (DateOnly?)null;
        var result = await _customerService.GetTransactionsAsync(id, CurrentUserId, fromDate, toDate, page, pageSize, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}

// ─── Transactions ──────────────────────────────────────────────────────────────
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ApiBaseController
{
    private readonly ITransactionService _txService;
    public TransactionsController(ITransactionService txService) => _txService = txService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto, CancellationToken ct)
    {
        var result = await _txService.CreateAsync(CurrentUserId, dto, ct);
        return result.Success ? StatusCode(201, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransactionDto dto, CancellationToken ct)
    {
        var result = await _txService.UpdateAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _txService.DeleteAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}

// ─── Collections ───────────────────────────────────────────────────────────────
[Route("api/collections")]
[Authorize]
public class CollectionsController : ApiBaseController
{
    private readonly ICollectionService _collectionService;
    public CollectionsController(ICollectionService collectionService) => _collectionService = collectionService;

    [HttpGet("daily/{date}")]
    public async Task<IActionResult> GetDaily(string date, CancellationToken ct)
        => Ok(await _collectionService.GetDailyAsync(CurrentUserId, DateOnly.Parse(date), ct));

    [HttpGet]
    public async Task<IActionResult> GetHistory(
        [FromQuery] string? from, [FromQuery] string? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 30,
        CancellationToken ct = default)
    {
        var f  = from != null ? DateOnly.Parse(from) : (DateOnly?)null;
        var t2 = to   != null ? DateOnly.Parse(to)   : (DateOnly?)null;
        return Ok(await _collectionService.GetHistoryAsync(CurrentUserId, f, t2, page, pageSize, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCollectionDto dto, CancellationToken ct)
    {
        var result = await _collectionService.CreateAsync(CurrentUserId, dto, ct);
        return result.Success ? StatusCode(201, result) : BadRequest(result);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate([FromBody] List<CreateCollectionDto> dtos, CancellationToken ct)
    {
        var result = await _collectionService.BulkCreateAsync(CurrentUserId, dtos, ct);
        return result.Success ? StatusCode(201, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCollectionDto dto, CancellationToken ct)
    {
        var result = await _collectionService.UpdateAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _collectionService.DeleteAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("monthly-summary")]
    public async Task<IActionResult> GetMonthlySummary(
        [FromQuery] int month, [FromQuery] int year, CancellationToken ct)
        => Ok(await _collectionService.GetMonthlySummaryAsync(CurrentUserId, month, year, ct));
}

// ─── Deliveries ────────────────────────────────────────────────────────────────
[Route("api/deliveries")]
[Authorize]
public class DeliveriesController : ApiBaseController
{
    private readonly IDeliveryService _deliveryService;
    public DeliveriesController(IDeliveryService deliveryService) => _deliveryService = deliveryService;

    [HttpGet("daily/{date}")]
    public async Task<IActionResult> GetDaily(string date, CancellationToken ct)
        => Ok(await _deliveryService.GetDailyAsync(CurrentUserId, DateOnly.Parse(date), ct));

    [HttpGet]
    public async Task<IActionResult> GetHistory(
        [FromQuery] string? from, [FromQuery] string? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 30,
        CancellationToken ct = default)
    {
        var f  = from != null ? DateOnly.Parse(from) : (DateOnly?)null;
        var t2 = to   != null ? DateOnly.Parse(to)   : (DateOnly?)null;
        return Ok(await _deliveryService.GetHistoryAsync(CurrentUserId, f, t2, page, pageSize, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeliveryDto dto, CancellationToken ct)
    {
        var result = await _deliveryService.CreateAsync(CurrentUserId, dto, ct);
        return result.Success ? StatusCode(201, result) : BadRequest(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCollectionDto dto, CancellationToken ct)
    {
        var result = await _deliveryService.UpdateAsync(id, CurrentUserId, dto, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _deliveryService.DeleteAsync(id, CurrentUserId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
