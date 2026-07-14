using CarSearch.Api.Business;
using CarSearch.Api.DTOs;
using CarSearch.Api.Mapping;
using Microsoft.AspNetCore.Mvc;

namespace CarSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarSearchController : ControllerBase
{
    private readonly ICarSearchService _carSearchService;
    private readonly FilterMapper _filterMapper;
    private readonly StockMapper _stockMapper;
    private readonly ILogger<CarSearchController> _logger;

    public CarSearchController(
        ICarSearchService carSearchService,
        FilterMapper filterMapper,
        StockMapper stockMapper,
        ILogger<CarSearchController> logger)
    {
        _carSearchService = carSearchService;
        _filterMapper = filterMapper;
        _stockMapper = stockMapper;
        _logger = logger;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchCars([FromQuery] CarSearchRequestDto request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Search request received for page {Page} and page size {PageSize}", request.Page, request.PageSize);

        if (request is null)
        {
            return BadRequest("Request payload is required.");
        }

        if (request.Page < 1 || request.PageSize < 1 || request.PageSize > 100)
        {
            return BadRequest("Page must be at least 1 and page size must be between 1 and 100.");
        }

        if (request.MinBudget > 0 && request.MaxBudget > 0 && request.MinBudget > request.MaxBudget)
        {
            return BadRequest("MinBudget cannot be greater than MaxBudget.");
        }

        var filters = _filterMapper.ToFilters(request);
        var stockResponse = await _carSearchService.SearchCarsAsync(filters, cancellationToken);
        var stockResponseDtos = _stockMapper.ToDtos(stockResponse);

        _logger.LogInformation("Returning {Count} cars for request", stockResponseDtos.Count);
        return Ok(stockResponseDtos);
    }
}

