namespace DeliveriesApp.Models
{
	public sealed class SalesOrder
	{
		public string OrderNumber { get; set; } = string.Empty;
		public string CustomerName { get; set; } = string.Empty;
		public decimal TotalPounds { get; set; }
		public DateTime DeliveryDate { get; set; }
	}
}