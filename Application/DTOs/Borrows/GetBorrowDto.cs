using System;

namespace Application.DTOs.Borrows;

public class GetBorrowDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = null!;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
