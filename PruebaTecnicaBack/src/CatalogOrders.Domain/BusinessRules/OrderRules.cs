namespace CatalogOrders.Domain.BusinessRules;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Interfaces.Services;

public static class OrderRules
{
    public static Result Validate(List<OrderItemRequest> items)
    {
        if (items == null || !items.Any())
            return Result.Failure("La orden debe contener al menos un ítem.");

        foreach (var item in items)
        {
            if (item.RequestedQuantity <= 0)
                return Result.Failure(
                    $"La cantidad del producto '{item.ProductName}' debe ser mayor a cero.");

            if (item.UnitPrice <= 0)
                return Result.Failure(
                    $"El precio del producto '{item.ProductName}' es inválido.");

            if (item.AvailableStock < item.RequestedQuantity)
                return Result.Failure(
                    $"Stock insuficiente para '{item.ProductName}'. " +
                    $"Disponible: {item.AvailableStock}, solicitado: {item.RequestedQuantity}.");
        }

        return Result.Success();
    }
}