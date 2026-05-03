namespace CatalogOrders.Domain.Entities;

using CatalogOrders.Domain.Common;

public class Category : AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navegación
    //public ICollection<Product> Products { get; set; } = new List<Product>();
}