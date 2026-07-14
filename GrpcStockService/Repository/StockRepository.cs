using System.Data;
using System.Text;
using Dapper;
using GrpcStockService.Database;
using GrpcStockService.Entities;

namespace GrpcStockService.Repository;

public class StockRepository : IStockRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StockRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Stock>> GetStocksAsync(StockRequest request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 10;
        var sortBy = request.SortBy?.Trim().ToLowerInvariant() ?? string.Empty;

        var sqlBuilder = new StringBuilder("select * from Stock where 1=1");
        var parameters = new DynamicParameters();

        if (request.MinBudget > 0)
        {
            sqlBuilder.Append(" and price >= @MinBudget");
            parameters.Add("@MinBudget", request.MinBudget);
        }

        if (request.MaxBudget > 0)
        {
            sqlBuilder.Append(" and price <= @MaxBudget");
            parameters.Add("@MaxBudget", request.MaxBudget);
        }

        if (request.MakeIds.Count > 0)
        {
            sqlBuilder.Append(" and MakeId in @MakeIds");
            parameters.Add("@MakeIds", request.MakeIds);
        }

        if (request.FuelTypes.Count > 0)
        {
            sqlBuilder.Append(" and FuelType in @FuelTypes");
            parameters.Add("@FuelTypes", request.FuelTypes);
        }

        switch (sortBy)
        {
            case "priceasc":
                sqlBuilder.Append(" order by Price asc");
                break;
            case "pricedesc":
                sqlBuilder.Append(" order by Price desc");
                break;
            case "distance":
                sqlBuilder.Append(" order by Distance asc");
                break;
            case "year":
                sqlBuilder.Append(" order by MakeYear desc");
                break;
            default:
                sqlBuilder.Append(" order by Id asc");
                break;
        }

        sqlBuilder.Append(" limit @PageSize offset @Offset");
        parameters.Add("@PageSize", pageSize);
        parameters.Add("@Offset", (page - 1) * pageSize);

        return await connection.QueryAsync<Stock>(
            new CommandDefinition(sqlBuilder.ToString(), parameters, cancellationToken: cancellationToken));
    }
}
