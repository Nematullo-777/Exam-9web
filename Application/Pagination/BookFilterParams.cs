using System;

namespace Application.Pagination;

public class BookFilterParams
{
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? PageSize { get; set; }
    public int PageNumber { get; set; }
    public int TotalCount { get; set; }
}
