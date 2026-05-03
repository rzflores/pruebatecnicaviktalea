namespace CatalogOrders.OrderService.DTOs;

public class OrderProcessResponse
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<OrderProcessItemResponse> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class OrderProcessItemResponse
{
    public Guid ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}