using System.ComponentModel.DataAnnotations;

namespace CarSearch.Api.DTOs;

public class CarSearchRequestDto
{
    public List<int> MakeIds { get; set; } = [];
    public List<int> FuelTypes { get; set; } = [];

    [Range(0, int.MaxValue, ErrorMessage = "MinBudget must be greater than or equal to 0.")]
    public int MinBudget { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "MaxBudget must be greater than or equal to 0.")]
    public int MaxBudget { get; set; }

    public string SortBy { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Page must be at least 1.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}