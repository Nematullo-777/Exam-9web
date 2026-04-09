using System;

namespace Application.DTOs.Members;

public class GetMemberDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime RegisteredAt { get; set; }
}
