using Microsoft.AspNetCore.Mvc;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure();
var app = builder.Build();

app.MapPost("/api/orders", ([FromBody] PutOrderRequest request, OrdersService service) =>
{
    var order = service.CreateOrder(request.UserId, request.Amount, request.Description);
    return Results.Created($"/api/orders/{order.Id}", order);
});

app.MapGet("/api/orders", (int userId, OrdersService service) =>
{
    var orders = service.GetOrdersByUser(userId);
    return Results.Ok(orders);
});

app.MapGet("/api/orders/{orderId}", (int orderId, OrdersService service) =>
{
    var order = service.GetOrder(orderId);
    return order != null ? Results.Ok(order) : Results.NotFound();
});

app.Run();