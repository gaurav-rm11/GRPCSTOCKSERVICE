namespace CarSearch.Api.Entities;

public class Filters
{
    public List<int> MakeIds { get; set; } = [];
    public List<FuelType> FuelTypes { get; set; } = [];
    public int MinimumBudget { get; set; }
    public int MaximumBudget { get; set; }
    public string SortBy { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}