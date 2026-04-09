using System;

namespace Application.DTOs.Borrows;

public class CreateBorrowDto
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
}
