using System;

namespace Application.DTOs.Books;

public class BorrowInfoDto
{
    public int BorrowId { get; set; }
    public string MemberName { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
