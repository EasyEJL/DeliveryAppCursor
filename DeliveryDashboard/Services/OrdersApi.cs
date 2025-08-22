using System.Net.Http.Json;
using DeliveryDashboard.Models;

namespace DeliveryDashboard.Services;

public interface IOrdersApi
{
	Task<DashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default);
	Task SendNowAsync(string salesOrderNumber, CancellationToken cancellationToken = default);
}

public sealed class OrdersApi : IOrdersApi
{
	private readonly HttpClient _httpClient;
	public OrdersApi(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<DashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
	{
		var resp = await _httpClient.GetFromJsonAsync<DashboardResponse>("deliveries/dashboard", cancellationToken);
		return resp ?? new DashboardResponse();
	}

	public async Task SendNowAsync(string salesOrderNumber, CancellationToken cancellationToken = default)
	{
		var response = await _httpClient.PostAsync($"deliveries/{Uri.EscapeDataString(salesOrderNumber)}/send", content: null, cancellationToken);
		response.EnsureSuccessStatusCode();
	}
}