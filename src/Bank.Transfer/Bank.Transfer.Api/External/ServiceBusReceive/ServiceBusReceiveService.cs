using Azure.Messaging.ServiceBus;
using Bank.Transfer.Api.Domain.Constants;
using Bank.Transfer.Api.Domain.Events;
using MediatR;

namespace Bank.Transfer.Api.External.ServiceBusReceive
{
    public class ServiceBusReceiveService : BackgroundService
    {
        private readonly ServiceBusClient _client;
        private readonly IMediator _mediator;
        private readonly List<ServiceBusProcessor> _processors;

        public ServiceBusReceiveService(IConfiguration configuration, IMediator mediator)
        {
            _mediator = mediator;
            _client = new ServiceBusClient(configuration.GetConnectionString("ServiceBus"));

            var subscriptions = new[]
            {
                ReceivedSubscriptionsConstants.TRANSFER_INITIATED
            };

            _processors = subscriptions.Select(d =>
            {
                var processor = _client.CreateProcessor(configuration.GetSection("ServiceBus").GetValue<string>("topic"), d);

                processor.ProcessMessageAsync += async args => await Process(args, d);
                processor.ProcessErrorAsync += Processor_ProcessErrorAsync;
                return processor;
            }).ToList();
        }

        public override async void Dispose()
        {
            await Task.WhenAll(_processors.Select(d => d.DisposeAsync().AsTask()));
            await _client.DisposeAsync();
            base.Dispose();
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await Task.WhenAll(_processors.Select(d => d.StopProcessingAsync()));
            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.WhenAll(_processors.Select(p => p.StartProcessingAsync()));
            await Task.Run(() => stoppingToken.WaitHandle.WaitOne(), stoppingToken);
        }

        private async Task Process(ProcessMessageEventArgs args, string subscription)
        {
            var body = args.Message.Body.ToString();

            await _mediator.Publish(new ProcessEvent(body, subscription));
            await args.CompleteMessageAsync(args.Message);
        }

        private async Task Processor_ProcessErrorAsync(ProcessErrorEventArgs arg)
        {
            //return Task.CompletedTask;
        }
    }
}