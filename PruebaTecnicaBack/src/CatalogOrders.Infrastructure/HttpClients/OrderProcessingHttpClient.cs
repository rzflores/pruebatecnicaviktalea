namespace CatalogOrders.Infrastructure.HttpClients;

using System.Net.Http.Json;
using CatalogOrders.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;

public class OrderProcessingHttpClient : IOrderProcessingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public OrderProcessingHttpClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(config["OrderService:BaseUrl"]!);
        _config = config;
        //httpClient.DefaultRequestHeaders.Add("X-Api-Key", config["OrderService:ApiKey"]);
    }

    public async Task<OrderProcessingResult> ProcessAsync(List<OrderItemRequest> items)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "internal/orders/process");

        request.Headers.TryAddWithoutValidation(
            "X-Api-Key",
            _config["OrderService:ApiKey"]);

        request.Content = JsonContent.Create(new
        {
            Items = items.Select(i => new
            {
                i.ProductId,
                i.ProductName,
                i.UnitPrice,
                i.AvailableStock,
                i.RequestedQuantity
            })
        });


        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OrderProcessingResult>();

        return result!;
    }
}