using System;

namespace Application.DTOs.Books;

public class GetBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
}
