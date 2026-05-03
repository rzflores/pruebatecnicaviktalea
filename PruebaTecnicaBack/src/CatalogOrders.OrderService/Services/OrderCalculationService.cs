namespace CatalogOrders.OrderService.Services;

using CatalogOrders.OrderService.DTOs;
using CatalogOrders.OrderService.Validators;

public class OrderCalculationService : IOrderCalculationService
{
    private readonly OrderValidator _validator;

    public OrderCalculationService(OrderValidator validator)
    {
        _validator = validator;
    }

    public OrderProcessResponse Process(OrderProcessRequest request)
    {
        var errors = _validator.Validate(request);

        if (errors.Any())
            return new OrderProcessResponse { IsValid = false, Errors = errors };

        var items = request.Items.Select(i => new OrderProcessItemResponse
        {
            ProductId = i.ProductId,
            UnitPrice = i.UnitPrice,
            Quantity = i.RequestedQuantity,
            Subtotal = i.UnitPrice * i.RequestedQuantity
        }).ToList();

        return new OrderProcessResponse
        {
            IsValid = true,
            Items = items,
            Total = items.Sum(i => i.Subtotal)
        };
    }
}