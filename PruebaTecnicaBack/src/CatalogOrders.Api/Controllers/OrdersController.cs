namespace CatalogOrders.Api.Controllers;

using CatalogOrders.Api.DTOs.Orders;
using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderProcessingService _orderProcessingService;

    public OrdersController(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IOrderProcessingService orderProcessingService)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _orderProcessingService = orderProcessingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] OrderFilterRequest filter)
    {
        var result = await _orderRepository.GetAllAsync(
            filter.Page, filter.PageSize, filter.Status);

        return Ok(new
        {
            items = result.Items.Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status,
                Total = o.Total
            }),
            totalCount = result.TotalCount,
            totalPages = result.TotalPages,
            page = result.Page
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id);
        if (order is null) return NotFound(new { message = "Orden no encontrada." });

        return Ok(new OrderDetailDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            Total = order.Total,
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.Subtotal
            }).ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        if (request.Items is null || !request.Items.Any())
            return BadRequest(new { message = "La orden debe contener al menos un ítem." });

        // Obtener productos de la base de datos
        var productIds = request.Items.Select(i => i.ProductId).ToList();
        var products = await _productRepository.GetByIdsAsync(productIds);

        // Verificar que todos los productos existen y están activos
        foreach (var item in request.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is null || !product.IsActive)
                return BadRequest(new { message = $"Producto {item.ProductId} no encontrado o inactivo." });
        }

        // Armar request para el servicio interno
        var processingItems = request.Items.Select(i =>
        {
            var product = products.First(p => p.Id == i.ProductId);
            return new OrderItemRequest
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                AvailableStock = product.Stock,
                RequestedQuantity = i.Quantity
            };
        }).ToList();

        // Llamar al servicio interno
        var processingResult = await _orderProcessingService.ProcessAsync(processingItems);

        if (!processingResult.IsValid)
            return UnprocessableEntity(new { errors = processingResult.Errors });

        // Persistir la orden
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Confirmed,
            Total = processingResult.Total,
            Items = processingResult.Items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.Subtotal
            }).ToList()
        };

        // Descontar stock
        foreach (var item in processingResult.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            product.Stock -= item.Quantity;
            _productRepository.Update(product);
        }

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            Total = order.Total
        });
    }
}