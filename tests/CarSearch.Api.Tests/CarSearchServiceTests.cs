using CarSearch.Api.Business;
using CarSearch.Api.Entities;
using CarSearch.Api.Grpc;
using Microsoft.Extensions.Logging;
using Moq;

namespace CarSearch.Api.Tests;

public class CarSearchServiceTests
{
    [Fact]
    public async Task SearchCarsAsync_ShouldMarkValueForMoney_WhenCriteriaMatch()
    {
        var grpcClient = new Mock<IStockGrpcClient>();
        var logger = new Mock<ILogger<CarSearchService>>();

        grpcClient
            .Setup(x => x.SearchCarsAsync(It.IsAny<Filters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Stock>
            {
                new() { Price = 150000, Distance = 5000 }
            });

        var service = new CarSearchService(grpcClient.Object, logger.Object);

        var result = await service.SearchCarsAsync(new Filters(), CancellationToken.None);

        Assert.Single(result);
        Assert.True(result[0].IsValueForMoney);
    }

    
}
