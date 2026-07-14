using CarSearch.Api.Entities;
using CarSearch.Api.Grpc;

namespace CarSearch.Api.Business;

public class CarSearchService : ICarSearchService
{
    private readonly IStockGrpcClient _stockGrpcClient;
    private readonly ILogger<CarSearchService> _logger;

    public CarSearchService(IStockGrpcClient stockGrpcClient, ILogger<CarSearchService> logger)
    {
        _stockGrpcClient = stockGrpcClient;
        _logger = logger;
    }

    public async Task<List<Stock>> SearchCarsAsync(Filters filters, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Searching cars with {MakeCount} make filters and {FuelCount} fuel filters", filters.MakeIds.Count, filters.FuelTypes.Count);

        var stockResponse = await _stockGrpcClient.SearchCarsAsync(filters, cancellationToken);

        foreach (var stock in stockResponse)
        {
            stock.IsValueForMoney = stock.Distance < 10000 && stock.Price < 200000;
        }

        _logger.LogInformation("Completed car search with {Count} results", stockResponse.Count);
        return stockResponse;
    }
}
