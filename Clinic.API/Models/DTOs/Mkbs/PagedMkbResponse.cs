namespace Clinic.API.Models.DTOs.Mkbs;

public class PagedMkbResponse
{
    public List<MkbResponse> Items { get; set; } = new();

    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }

    public string Search { get; set; } = string.Empty;

    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}