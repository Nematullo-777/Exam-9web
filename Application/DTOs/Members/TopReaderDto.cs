using System;

namespace Application.DTOs.Members;

public class TopReaderDto
{
    public string MemberName { get; set; } = null!;
    public int TotalBorrows { get; set; }
}
