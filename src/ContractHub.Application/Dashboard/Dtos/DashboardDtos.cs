namespace ContractHub.Application.Dashboard.Dtos;

public class DashboardSummaryDto
{
    public int TotalContracts { get; set; }
    public int ActiveContracts { get; set; }
    public int ExpiredContracts { get; set; }
    public int PendingContracts { get; set; }
    public int TotalClients { get; set; }
    public int UnreadNotifications { get; set; }
}

