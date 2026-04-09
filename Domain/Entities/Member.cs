namespace Domain.Entities;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    
    public DateTime RegisteredAt { get; set; }
    public List<Borrow> Borrows { get; set; } = [];
}
