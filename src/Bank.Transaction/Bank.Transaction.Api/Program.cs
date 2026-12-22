using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using Bank.Transaction.Api.Application.Features.Handlers;
using Bank.Transaction.Api.Application.Features.Process;
using Bank.Transaction.Api.External.ServiceBusReceive;
using Bank.Transaction.Api.External.ServiceBusSender;
using Bank.Transaction.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DatabaseService>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("TransactionSqlDb"));
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddSingleton<IServiceBusSenderService, ServiceBusSenderService>();
builder.Services.AddHostedService<ServiceBusReceiveService>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));

var app = builder.Build();


app.MapGet("/transaction", async ([FromServices] IDatabaseService _service) =>
{
    var data = await _service.Transactions.ToListAsync();
    
    return data;
});

app.Run();
