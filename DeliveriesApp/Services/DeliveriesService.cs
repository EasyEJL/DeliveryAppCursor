using System.Net.Http.Json;
using DeliveriesApp.Models;
using Microsoft.Identity.Web;
using Microsoft.Extensions.Options;

namespace DeliveriesApp.Services
{
	public interface IDeliveriesService
	{
		Task<List<SalesOrder>> GetTodaysDeliveriesAsync(CancellationToken cancellationToken = default);
		Task<List<SalesOrder>> GetTomorrowsDeliveriesAsync(CancellationToken cancellationToken = default);
		Task<List<SalesOrder>> GetFutureDeliveriesAsync(CancellationToken cancellationToken = default);
		Task SendNowAsync(string orderNumber, CancellationToken cancellationToken = default);
	}

	public sealed class DeliveriesService : IDeliveriesService
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly ITokenAcquisition _tokenAcquisition;
		private readonly Options.DeliveriesApiOptions _options;

		public DeliveriesService(IHttpClientFactory httpClientFactory, ITokenAcquisition tokenAcquisition, IOptions<Options.DeliveriesApiOptions> options)
		{
			_httpClientFactory = httpClientFactory;
			_tokenAcquisition = tokenAcquisition;
			_options = options.Value;
		}

		public async Task<List<SalesOrder>> GetTodaysDeliveriesAsync(CancellationToken cancellationToken = default)
		{
			return await GetOrdersAsync("/deliveries/today", cancellationToken);
		}

		public async Task<List<SalesOrder>> GetTomorrowsDeliveriesAsync(CancellationToken cancellationToken = default)
		{
			return await GetOrdersAsync("/deliveries/tomorrow", cancellationToken);
		}

		public async Task<List<SalesOrder>> GetFutureDeliveriesAsync(CancellationToken cancellationToken = default)
		{
			return await GetOrdersAsync("/deliveries/future", cancellationToken);
		}

		public async Task SendNowAsync(string orderNumber, CancellationToken cancellationToken = default)
		{
			var client = await CreateAuthorizedClientAsync(cancellationToken);
			using var request = new HttpRequestMessage(HttpMethod.Post, $"/deliveries/{Uri.EscapeDataString(orderNumber)}/send");
			using var response = await client.SendAsync(request, cancellationToken);
			response.EnsureSuccessStatusCode();
		}

		private async Task<List<SalesOrder>> GetOrdersAsync(string relativePath, CancellationToken cancellationToken)
		{
			var client = await CreateAuthorizedClientAsync(cancellationToken);
			var orders = await client.GetFromJsonAsync<List<SalesOrder>>(relativePath, cancellationToken);
			return orders ?? new List<SalesOrder>();
		}

		private async Task<HttpClient> CreateAuthorizedClientAsync(CancellationToken cancellationToken)
		{
			var client = _httpClientFactory.CreateClient("DeliveriesApi");
			var token = await _tokenAcquisition.GetAccessTokenForUserAsync(new[] { _options.Scope });
			client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
			return client;
		}
	}
}