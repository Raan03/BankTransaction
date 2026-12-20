using Bank.Transfer.Api.Application.Database;
using Bank.Transfer.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<DatabaseService>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("TransferSqlDb"));
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGet("/transfer", async ([FromServices] IDatabaseService _service) =>
{
    return await _service.Transfers.ToListAsync();
});

app.Run();