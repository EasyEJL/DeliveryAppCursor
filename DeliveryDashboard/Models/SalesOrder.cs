namespace DeliveryDashboard.Models;

public sealed class SalesOrder
{
	public string SalesOrderNumber { get; set; } = string.Empty;
	public string CustomerName { get; set; } = string.Empty;
	public int TotalPounds { get; set; }
	public bool IsPulled { get; set; }
}

public sealed class DashboardResponse
{
	public IReadOnlyList<SalesOrder> Today { get; init; } = Array.Empty<SalesOrder>();
	public IReadOnlyList<SalesOrder> Tomorrow { get; init; } = Array.Empty<SalesOrder>();
	public IReadOnlyList<SalesOrder> Future { get; init; } = Array.Empty<SalesOrder>();
}