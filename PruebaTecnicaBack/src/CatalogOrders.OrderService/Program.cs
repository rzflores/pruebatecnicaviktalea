using CatalogOrders.OrderService.Middleware;
using CatalogOrders.OrderService.Services;
using CatalogOrders.OrderService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI
builder.Services.AddScoped<OrderValidator>();
builder.Services.AddScoped<IOrderCalculationService, OrderCalculationService>();

var app = builder.Build();

// Protección con API Key — antes de cualquier controller
app.UseMiddleware<ApiKeyMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();