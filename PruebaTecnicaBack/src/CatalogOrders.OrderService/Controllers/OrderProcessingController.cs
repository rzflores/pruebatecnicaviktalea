namespace CatalogOrders.OrderService.Controllers;

using CatalogOrders.OrderService.DTOs;
using CatalogOrders.OrderService.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("internal/orders")]
public class OrderProcessingController : ControllerBase
{
    private readonly IOrderCalculationService _calculationService;

    public OrderProcessingController(IOrderCalculationService calculationService)
    {
        _calculationService = calculationService;
    }

    [HttpPost("process")]
    public IActionResult Process([FromBody] OrderProcessRequest request)
    {
        var result = _calculationService.Process(request);

        if (!result.IsValid)
            return UnprocessableEntity(result);

        return Ok(result);
    }
}