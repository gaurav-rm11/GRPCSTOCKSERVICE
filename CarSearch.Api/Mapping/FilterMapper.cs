using CarSearch.Api.DTOs;
using CarSearch.Api.Entities;

namespace CarSearch.Api.Mapping;

public class FilterMapper
{
    public Filters ToFilters(CarSearchRequestDto requestDto)
    {
        return new Filters
        {
            MakeIds = requestDto.MakeIds ?? [],
            FuelTypes = requestDto.FuelTypes?.Select(x => (FuelType)x).ToList() ?? [],
            MinimumBudget = requestDto.MinBudget,
            MaximumBudget = requestDto.MaxBudget,
            SortBy = requestDto.SortBy ?? string.Empty,
            Page = requestDto.Page,
            PageSize = requestDto.PageSize
        };
    }
}