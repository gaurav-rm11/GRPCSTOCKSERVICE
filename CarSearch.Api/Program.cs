using CarSearch.Api.Business;
using CarSearch.Api.Grpc;
using CarSearch.Api.Mapping;
using CarSearch.Api.Middleware;
using GrpcStockService;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CarSearch API",
        Version = "v1"
    });
});

builder.Services.AddScoped<ICarSearchService, CarSearchService>();
builder.Services.AddScoped<FilterMapper>();
builder.Services.AddScoped<StockMapper>();

builder.Services.AddGrpcClient<Stocks.StocksClient>(options =>
{
    var grpcUrl = builder.Configuration["Grpc:StockServiceUrl"] ?? "http://localhost:5012";
    options.Address = new Uri(grpcUrl);
});

builder.Services.AddScoped<IStockGrpcClient, StockGrpcClient>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();


app.Run();

