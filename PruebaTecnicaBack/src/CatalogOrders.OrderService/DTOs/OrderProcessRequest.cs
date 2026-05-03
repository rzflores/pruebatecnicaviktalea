namespace CatalogOrders.OrderService.DTOs;

public class OrderProcessRequest
{
    public List<OrderProcessItemRequest> Items { get; set; } = new();
}

public class OrderProcessItemRequest
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int AvailableStock { get; set; }
    public int RequestedQuantity { get; set; }
}