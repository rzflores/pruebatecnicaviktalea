namespace CatalogOrders.OrderService.Services;

using CatalogOrders.OrderService.DTOs;

public interface IOrderCalculationService
{
    OrderProcessResponse Process(OrderProcessRequest request);
}