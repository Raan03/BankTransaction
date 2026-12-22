using Bank.Balance.Api.Application.Database;
using Bank.Balance.Api.Application.External.ServiceBusSender;
using Bank.Balance.Api.Domain.Constants;
using Bank.Balance.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Bank.Balance.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IServiceBusSenderService _serviceBusSenderService;

        public ProcessService(IDatabaseService databaseService, IServiceBusSenderService serviceBusSenderService)
        {
            this._databaseService = databaseService;
            this._serviceBusSenderService = serviceBusSenderService;
        }

        public async Task Execute(string message, string subscription)
        {
            switch (subscription)
            {
                case ReceivedSubscriptionsConstants.BALANCE_INITIATED:
                    await BalanceInitiated(message);
                    break;
                case ReceivedSubscriptionsConstants.TRANSFER_CONFIRMED_BALANCE:
                    await TransferConfirmedBalance(message);
                    break;
                case ReceivedSubscriptionsConstants.TRANSFER_FAILED_BALANCE:
                    await TransferFailedBalance(message);
                    break;
            }
        }

        private async Task TransferConfirmedBalance(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.COMPLETED;

            await ProcessDatabase(entity);
        }

        private async Task TransferFailedBalance(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.CANCELED;

            await ProcessDatabase(entity);
        }

        private async Task BalanceInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var savedEntity = await ProcessDatabase(entity);

            var eventModel = new { savedEntity.CorrelationId, savedEntity.CustomerId };

            if (savedEntity.Id != 0)
            {
                // MS Transaction
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_CONFIRMED);
            }
            else
            {
                // MS Transaction
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_FAILED);
            }
        }

        private async Task<BalanceEntity> ProcessDatabase(BalanceEntity entity)
        {
            var existingEntity = await _databaseService.Balances.FirstOrDefaultAsync(d => d.CorrelationId == entity.CorrelationId);

            if (existingEntity == null)
            {
                entity.BalanceDate = DateTime.UtcNow;
                await _databaseService.Balances.AddAsync(entity);
                await _databaseService.SaveAsync();

                return entity;
            }
            else
            {
                existingEntity.BalanceDate = DateTime.UtcNow;
                existingEntity.CurrentState = entity.CurrentState;

                _databaseService.Balances.Update(existingEntity);

                return existingEntity;
            }
        }
    }
}
