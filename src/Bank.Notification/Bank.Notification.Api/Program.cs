using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Domain.Entities;
using Bank.Notification.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/notification", async ([FromServices] IDatabaseService _service) =>
{
    var entity = new NotificationEntity
    {
        CorrelationId = Guid.NewGuid().ToString(),
        Content = "Test string",
        TransactionState = true,
        Type = "email",
        CustomerId = 1
    };

    await _service.AddAsync(entity);

    return await _service.GetAllAsync();
});

app.Run();