namespace CarSearch.Api.Entities;

public class Stock
{
    public int Id { get; set; }
    public int MakeId { get; set; }
    public string MakeName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int MakeYear { get; set; }
    public FuelType FuelType { get; set; }
    public int Price { get; set; }
    public int Distance { get; set; }
    public string City { get; set; } = string.Empty;
    public bool IsValueForMoney { get; set; }
}
