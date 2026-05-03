namespace CatalogOrders.Domain.Entities;

using CatalogOrders.Domain.Common;

public class User : AuditableEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = UserRole.Operator;
    public bool IsActive { get; set; } = true;
}

public static class UserRole
{
    public const string Admin = "Admin";
    public const string Operator = "Operator";
}