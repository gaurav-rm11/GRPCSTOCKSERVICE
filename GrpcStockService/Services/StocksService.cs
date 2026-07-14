using Grpc.Core;
using GrpcStockService.Repository;

namespace GrpcStockService.Services;

public class StocksService : Stocks.StocksBase
{
    private readonly ILogger<StocksService> _logger;
    private readonly IStockRepository _stockRepository;

    public StocksService(ILogger<StocksService> logger, IStockRepository stockRepository)
    {
        _logger = logger;
        _stockRepository = stockRepository;
    }

    public override async Task<StockReply> GetStocks(StockRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Received stock request for page {Page} with size {PageSize}", request.Page, request.PageSize);

        try
        {
            var stocks = await _stockRepository.GetStocksAsync(request, context.CancellationToken);
            var reply = new StockReply();

            foreach (var item in stocks)
            {
                reply.Stocks.Add(new Stock
                {
                    Id = item.Id,
                    MakeId = item.MakeId,
                    MakeName = item.MakeName,
                    ModelName = item.ModelName,
                    MakeYear = item.MakeYear,
                    FuelType = item.FuelType,
                    Price = item.Price,
                    Distance = item.Distance,
                    City = item.City
                });
            }

            _logger.LogInformation("Returning {Count} stocks", reply.Stocks.Count);
            return reply;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing stock request");
            throw;
        }
    }
}