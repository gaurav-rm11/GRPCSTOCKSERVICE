using CarSearch.Api.Entities;
using GrpcStockService;

namespace CarSearch.Api.Grpc;

public class StockGrpcClient : IStockGrpcClient
{
    private readonly Stocks.StocksClient _client;
    private readonly ILogger<StockGrpcClient> _logger;

    public StockGrpcClient(Stocks.StocksClient client, ILogger<StockGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<List<CarSearch.Api.Entities.Stock>> SearchCarsAsync(Filters filters, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Calling gRPC stock service for page {Page} with size {PageSize}", filters.Page, filters.PageSize);

        var grpcRequest = new StockRequest
        {
            MinBudget = filters.MinimumBudget,
            MaxBudget = filters.MaximumBudget,
            SortBy = filters.SortBy,
            Page = filters.Page,
            PageSize = filters.PageSize
        };
        grpcRequest.MakeIds.AddRange(filters.MakeIds);
        grpcRequest.FuelTypes.AddRange(filters.FuelTypes.Select(x => (int)x));

        var grpcResponse = await _client.GetStocksAsync(grpcRequest, cancellationToken: cancellationToken);

        var stocks = grpcResponse.Stocks.Select(s => new CarSearch.Api.Entities.Stock
        {
            Id = s.Id,
            MakeId = s.MakeId,
            MakeName = s.MakeName,
            ModelName = s.ModelName,
            MakeYear = s.MakeYear,
            FuelType = (FuelType)s.FuelType,
            Price = s.Price,
            Distance = s.Distance,
            City = s.City,
            IsValueForMoney = false
        }).ToList();

        return stocks;
    }
}
