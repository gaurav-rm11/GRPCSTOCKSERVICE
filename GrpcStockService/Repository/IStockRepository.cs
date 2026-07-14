using GrpcStockService.Entities;
using GrpcStockService;

namespace GrpcStockService.Repository;

public interface IStockRepository
{
    Task<IEnumerable<Stock>> GetStocksAsync(StockRequest request, CancellationToken cancellationToken);
}