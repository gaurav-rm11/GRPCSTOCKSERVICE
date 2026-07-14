using System.Data;

namespace GrpcStockService.Database;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}