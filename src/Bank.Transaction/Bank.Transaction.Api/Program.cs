using Bank.Transaction.Api.Application.Database;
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

var app = builder.Build();


app.MapGet("/transaction", async ([FromServices] IDatabaseService _service) =>
{
    var data = await _service.Transactions.ToListAsync();
    
    return data;
});

app.Run();
