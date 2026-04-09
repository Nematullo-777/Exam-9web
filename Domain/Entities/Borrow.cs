namespace Domain.Entities;

public class Borrow
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
