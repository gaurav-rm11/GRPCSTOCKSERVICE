using CarSearch.Api.Entities;

namespace CarSearch.Api.Grpc;

public interface IStockGrpcClient
{
    Task<List<Stock>> SearchCarsAsync(Filters filters, CancellationToken cancellationToken);
}