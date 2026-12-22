using Bank.Gateway.Api.Api.Endpoint;
using Bank.Gateway.Api.Application.External.ServiceBusSender;
using Bank.Gateway.Api.Application.Features;
using Bank.Gateway.Api.External.ServiceBusSender;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IServiceBusSenderService, ServiceBusSenderService>();
builder.Services.AddSingleton<IProcessService, ProcessService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
ApiGatewayEndpoint.GatewayEndpoint(app);

app.Run();
