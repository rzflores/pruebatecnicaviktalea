namespace CatalogOrders.OrderService.Validators;

using CatalogOrders.OrderService.DTOs;

public class OrderValidator
{
    public List<string> Validate(OrderProcessRequest request)
    {
        var errors = new List<string>();

        if (request.Items == null || !request.Items.Any())
        {
            errors.Add("La orden debe contener al menos un ítem.");
            return errors;
        }

        foreach (var item in request.Items)
        {
            if (item.RequestedQuantity <= 0)
                errors.Add(
                    $"La cantidad del producto '{item.ProductName}' debe ser mayor a cero.");

            if (item.UnitPrice <= 0)
                errors.Add(
                    $"El precio del producto '{item.ProductName}' es inválido.");

            if (item.AvailableStock < item.RequestedQuantity)
                errors.Add(
                    $"Stock insuficiente para '{item.ProductName}'. " +
                    $"Disponible: {item.AvailableStock}, solicitado: {item.RequestedQuantity}.");
        }

        return errors;
    }
}