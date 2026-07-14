namespace GrpcStockService.Entities;

public class Stock
{
    public int Id { get; set; }
    public int MakeId { get; set; }
    public string MakeName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public int MakeYear { get; set; }
    public int FuelType { get; set; }
    public int Price { get; set; }
    public int Distance { get; set; }
    public string City { get; set; } = "";
}