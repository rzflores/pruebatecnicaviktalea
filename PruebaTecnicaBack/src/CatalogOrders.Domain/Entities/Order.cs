namespace CatalogOrders.Domain.Entities;

using CatalogOrders.Domain.Common;

public class Order : AuditableEntity
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = OrderStatus.Pending;
    public decimal Total { get; set; }

    // Navegación
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}