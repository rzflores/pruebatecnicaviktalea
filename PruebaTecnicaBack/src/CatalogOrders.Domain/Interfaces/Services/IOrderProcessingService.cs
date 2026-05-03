namespace CatalogOrders.Domain.Interfaces.Services;


public interface IOrderProcessingService
{
    Task<OrderProcessingResult> ProcessAsync(List<OrderItemRequest> items);
}

public class OrderItemRequest
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int AvailableStock { get; set; }
    public int RequestedQuantity { get; set; }
}

public class OrderProcessingResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<OrderItemCalculated> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class OrderItemCalculated
{
    public Guid ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}