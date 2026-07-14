using GrpcStockService.Database;
using GrpcStockService.Repository;
using GrpcStockService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddSingleton<IDbConnectionFactory, MySqlConnectionFactory>();
builder.Services.AddScoped<IStockRepository, StockRepository>();

var app = builder.Build();

app.MapGrpcService<StocksService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();
