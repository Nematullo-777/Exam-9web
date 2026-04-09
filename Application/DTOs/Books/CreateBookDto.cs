using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Books;

public class CreateBookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = null!;

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(1000, 9999)]
    public int PublishedYear { get; set; }

    public int CategoryId { get; set; }
}
