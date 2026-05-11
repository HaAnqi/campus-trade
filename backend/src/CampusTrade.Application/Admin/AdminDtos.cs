namespace CampusTrade.Application.Admin;

public class AdminDashboardDto
{
    public int UserCount { get; set; }
    public int PendingReviewProducts { get; set; }
    public int PendingConfirmOrders { get; set; }
    public int ProductTotal { get; set; }
}
