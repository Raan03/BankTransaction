using Bank.Gateway.Api.Api.Endpoint;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.
ApiGatewayEndpoint.GatewayEndpoint(app);

app.Run();
