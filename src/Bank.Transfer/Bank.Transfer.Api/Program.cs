using Bank.Transfer.Api.Application.Database;
using Bank.Transfer.Api.Persistence.Database;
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

// make sure DB exists on first run
using var scoped = app.Services.CreateScope();
var db = scoped.ServiceProvider.GetRequiredService<IDatabaseService>();
await db.Database.EnsureCreatedAsync();

app.Run();