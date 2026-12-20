using Bank.Balance.Api.Application.Database;
using Bank.Balance.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<DatabaseService>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("BalanceSqlDb"));
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/balance", async ([FromServices]IDatabaseService _dbService) =>
{
    return await _dbService.Balances.ToListAsync();
});

app.Run();