using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Persistence.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.Run();