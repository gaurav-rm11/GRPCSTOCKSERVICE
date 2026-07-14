using System.Data;
using MySql.Data.MySqlClient;
using GrpcStockService.Database;
using Microsoft.Extensions.Configuration;

namespace GrpcStockService.Database;

public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("MySql");
        return new MySqlConnection(connectionString);
    }
}