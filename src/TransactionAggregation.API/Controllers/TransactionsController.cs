using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregation.Application.Commands;
using TransactionAggregation.Application.Queries;

namespace TransactionAggregation.API.Controllers;

/// <summary>
/// Transaction operations - protected by JWT authentication
/// All endpoints require valid Bearer token
/// </summary>
[ApiController]
[Route("api/v1/transactions")]
[Authorize] // ← All endpoints require authentication
[Produces("application/json")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(
        IMediator mediator,
        ILogger<TransactionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get transactions for a customer with optional filtering and pagination
    /// </summary>
    /// <remarks>
    /// **Authorization Required:** `transactions.read` permission
    /// 
    /// **Example Request:**
    /// ```
    /// GET /api/v1/transactions/CUST001?category=Groceries&amp;page=1&amp;pageSize=20
    /// Authorization: Bearer {your_jwt_token}
    /// ```
    /// 
    /// **Filtering Options:**
    /// - Date range: `startDate` and `endDate`
    /// - Category: `category` (e.g., "Groceries", "Dining")
    /// - Transaction type: `transactionType` ("Debit" or "Credit")
    /// - Amount range: `minAmount` and `maxAmount`
    /// 
    /// **Pagination:**
    /// - `page`: Page number (default: 1)
    /// - `pageSize`: Items per page (default: 50, max: 1000)
    /// </remarks>
    [HttpGet("{customerId}")]
    [Authorize(Policy = "CanReadTransactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetTransactions(
        string customerId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? category = null,
        [FromQuery] string? transactionType = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        _logger.LogInformation(
            "User {UserId} ({Email}) retrieving transactions for customer {CustomerId} - Page: {Page}, PageSize: {PageSize}",
            userId,
            userEmail,
            customerId,
            page,
            pageSize);

        var query = new GetTransactionsQuery(
            customerId,
            startDate,
            endDate,
            category,
            transactionType,
            minAmount,
            maxAmount,
            page,
            pageSize);

        var result = await _mediator.Send(query);

        _logger.LogInformation(
            "User {UserId} retrieved {TotalCount} transactions for customer {CustomerId}",
            userId,
            result.TotalCount,
            customerId);

        return Ok(result);
    }

    /// <summary>
    /// Get spending summary and category breakdown for a customer
    /// </summary>
    /// <remarks>
    /// **Authorization Required:** `transactions.read` permission
    /// 
    /// **Example Request:**
    /// ```
    /// GET /api/v1/transactions/CUST001/summary?startDate=2025-01-01&amp;endDate=2025-10-11
    /// Authorization: Bearer {your_jwt_token}
    /// ```
    /// 
    /// Returns aggregated statistics including:
    /// - Total debits and credits
    /// - Category breakdown with percentages
    /// - Average transaction amount
    /// - Transaction count by data source
    /// </remarks>
    [HttpGet("{customerId}/summary")]
    [Authorize(Policy = "CanReadTransactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSpendingSummary(
        string customerId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        _logger.LogInformation(
            "User {UserId} retrieving spending summary for customer {CustomerId}",
            userId,
            customerId);

        var query = new GetSpendingSummaryQuery(customerId, startDate, endDate);
        var result = await _mediator.Send(query);

        _logger.LogInformation(
            "User {UserId} retrieved spending summary for customer {CustomerId} - Total Transactions: {TotalTransactions}, Total Debits: {TotalDebits}",
            userId,
            customerId,
            result.TotalTransactions,
            result.TotalDebits);

        return Ok(result);
    }

    /// <summary>
    /// Refresh transactions from all data sources (Core Banking, Mobile, ATM)
    /// </summary>
    /// <remarks>
    /// **Authorization Required:** `transactions.refresh` permission  
    /// **Rate Limited:** 10 requests per minute, 50 per hour
    /// 
    /// **Example Request:**
    /// ```
    /// POST /api/v1/transactions/CUST001/refresh?forceRefresh=false
    /// Authorization: Bearer {your_jwt_token}
    /// ```
    /// 
    /// **Process:**
    /// 1. Fetches transactions from 3 sources in parallel
    /// 2. Removes duplicates across sources
    /// 3. Categorizes transactions using MCC codes
    /// 4. Saves new transactions to database
    /// 5. Returns metrics and performance data
    /// 
    /// **Parameters:**
    /// - `forceRefresh`: Skip cache and force fresh data fetch
    /// - `startDate`/`endDate`: Limit refresh to specific date range
    /// </remarks>
    [HttpPost("{customerId}/refresh")]
    [Authorize(Policy = "CanRefreshTransactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RefreshTransactions(
        string customerId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] bool forceRefresh = false)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        _logger.LogInformation(
            "User {UserId} ({Email}) initiating transaction refresh for customer {CustomerId} - ForceRefresh: {ForceRefresh}",
            userId,
            userEmail,
            customerId,
            forceRefresh);

        var command = new RefreshTransactionsCommand(
            customerId,
            startDate,
            endDate,
            forceRefresh);

        var result = await _mediator.Send(command);

        _logger.LogInformation(
            "User {UserId} successfully refreshed {TotalFetched} transactions for customer {CustomerId} ({NewTransactions} new, {Duplicates} duplicates removed) in {Duration}",
            userId,
            result.TotalFetched,
            customerId,
            result.NewTransactions,
            result.DuplicatesRemoved,
            result.Duration);

        return Ok(result);
    }
}