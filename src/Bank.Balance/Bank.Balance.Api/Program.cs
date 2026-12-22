using Bank.Balance.Api.Application.Database;
using Bank.Balance.Api.Application.External.ServiceBusSender;
using Bank.Balance.Api.Application.Features.Handlers;
using Bank.Balance.Api.Application.Features.Process;
using Bank.Balance.Api.External.ServiceBusReceive;
using Bank.Balance.Api.External.ServiceBusSender;
using Bank.Balance.Api.Persistence.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<DatabaseService>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("BalanceDb"));
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddSingleton<IServiceBusSenderService, ServiceBusSenderService>();
builder.Services.AddHostedService<ServiceBusReceiveService>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));

var app = builder.Build();

// Configure the HTTP request pipeline.

// make sure DB exists on first run
using var scoped = app.Services.CreateScope();
var db = scoped.ServiceProvider.GetRequiredService<IDatabaseService>();
await db.Database.EnsureCreatedAsync();

app.Run();