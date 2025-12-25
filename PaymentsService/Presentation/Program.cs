using Microsoft.AspNetCore.Mvc;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure();
var app = builder.Build();

app.MapPost("/api/accounts", ([FromBody] CreateAccountRequest request, AccountService service) =>
{
    bool created = service.CreateAccount(request.UserId);
    return created ? Results.Created($"api/accounts/{request.UserId}", null) : Results.Conflict("Account already exists!");
});

app.MapPost("/api/accounts/{userId}/deposit", (int userId, [FromBody] DepositRequest request, AccountService service) =>
{
    bool successed = service.Deposit(userId, request.Amount);
    return successed ? Results.Ok() : Results.BadRequest("Invalid amount or account does not exist!");
});

app.MapGet("/api/accounts/{userId}/balance", (int userId, AccountService service) =>
{
    var balance = service.GetBalance(userId);
    return balance.HasValue ? Results.Ok(new { Balance = balance.Value }) : Results.NotFound();
});

app.Run();