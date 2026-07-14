using CarSearch.Api.Entities;

public class StockResponseDto
{
    public int Id { get; set; }
    public int MakeId { get; set; }
    public string MakeName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public int MakeYear { get; set; }
    public FuelType FuelType { get; set; }
    public int Price { get; set; }
    public int Distance { get; set; }
    public string City { get; set; } = "";
    public string CarName { get; set; } = "";
    public string FormattedPrice { get; set; } = "";
    public bool IsValueForMoney { get; set; }
}