using System;

namespace Application.DTOs.Borrows;

public class DashboardStatisticsDto
{
    public int TotalBooks { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveBorrows { get; set; }
    public decimal TotalRevenue { get; set; }
}
