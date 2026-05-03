namespace CatalogOrders.Domain.Entities;

using CatalogOrders.Domain.Common;

public class Product : AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;

    // Relación
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}