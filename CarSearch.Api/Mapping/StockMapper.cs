using CarSearch.Api.DTOs;
using CarSearch.Api.Entities;

namespace CarSearch.Api.Mapping;

public class StockMapper
{
    public StockResponseDto ToDto(Stock stock)
    {
        return new StockResponseDto
        {
            Id = stock.Id,
            MakeId = stock.MakeId,
            MakeName = stock.MakeName,
            ModelName = stock.ModelName,
            MakeYear = stock.MakeYear,
            FuelType = stock.FuelType,
            Price = stock.Price,
            Distance = stock.Distance,
            City = stock.City,
            CarName = $"{stock.MakeYear} {stock.MakeName} {stock.ModelName}",
            FormattedPrice = FormatPrice(stock.Price),
            IsValueForMoney = stock.IsValueForMoney
        };
    }

    public List<StockResponseDto> ToDtos(List<Stock> stocks)
    {
        return stocks.Select(ToDto).ToList();
    }

    private static string FormatPrice(int price)
    {
        if (price >= 100000)
        {
            return $"{price / 100000} Lakh";
        }

        return $"{price / 1000}K";
    }
}