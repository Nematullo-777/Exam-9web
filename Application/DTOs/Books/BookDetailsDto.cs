using System;

namespace Application.DTOs.Books;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public string Category { get; set; } = null!;
    public List<BorrowInfoDto> Borrows { get; set; } = [];
}
