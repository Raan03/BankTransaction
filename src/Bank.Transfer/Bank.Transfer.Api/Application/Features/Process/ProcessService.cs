using Bank.Transfer.Api.Application.Database;
using Bank.Transfer.Api.Application.External.ServiceBusSender;
using Bank.Transfer.Api.Domain.Constants;
using Bank.Transfer.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Bank.Transfer.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IServiceBusSenderService _senderService;

        public ProcessService(IDatabaseService databaseService, IServiceBusSenderService senderService)
        {
            this._databaseService = databaseService;
            this._senderService = senderService;
        }

        public async Task Execute(string message)
        {
            await TransferInitiate(message);
        }

        private async Task TransferInitiate(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransferEntity>(message);

            await ProcessDatabase(entity);

            var eventModel = new { entity.CorrelationId, entity.CustomerId };

            if (entity.Id != 0)
            {
                await _senderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_CONFIRMED);
            }
            else
            {
                await _senderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_FAILED);
            }

        }

        private async Task<TransferEntity> ProcessDatabase(TransferEntity entity)
        {
            entity.TransferDate = DateTime.UtcNow;
            entity.CurrentState = CurrentStateConstants.COMPLETE;
            await _databaseService.Transfers.AddAsync(entity);
            await _databaseService.SaveAsync();

            return entity;
        }
    }
}
