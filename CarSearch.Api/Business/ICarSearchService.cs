
using CarSearch.Api.Entities;

namespace CarSearch.Api.Business;

public interface ICarSearchService
{
    Task<List<Stock>> SearchCarsAsync(
        Filters filters,
        CancellationToken cancellationToken);
}