using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using Bank.Transaction.Api.Domain.Constants;
using Bank.Transaction.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Bank.Transaction.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IServiceBusSenderService _serviceBus;

        public ProcessService(IDatabaseService databaseService, IServiceBusSenderService serviceBus)
        {
            this._databaseService = databaseService;
            this._serviceBus = serviceBus;
        }

        public async Task Execute(string message, string subscription)
        {
            switch (subscription)
            {
                case ReceivedSubscriptionsConstants.TRANSACTION_INITIATED:
                    await TransactionInitiated(message);
                    break;

                case ReceivedSubscriptionsConstants.BALANCE_CONFIRMED:
                    await BalanceConfirmed(message);
                    break;

                case ReceivedSubscriptionsConstants.BALANCE_FAILED:
                    await BalanceFailed(message);
                    break;

                case ReceivedSubscriptionsConstants.TRANSFER_CONFIRMED:
                    await TransferConfirmed(message);
                    break;

                case ReceivedSubscriptionsConstants.TRANSFER_FAILED:
                    await TransferFailed(message);
                    break;
            }
        }

        private async Task<TransactionEntity> ProcessDatabase(TransactionEntity entity)
        {
            var existingEntity = await _databaseService.Transactions.FirstOrDefaultAsync(e => e.CorrelationId == entity.CorrelationId);

            if (existingEntity == null)
            {
                entity.TransactionDate = DateTime.UtcNow;
                await _databaseService.Transactions.AddAsync(entity);
                await _databaseService.SaveAsync();

                return entity;
            }
            else
            {
                existingEntity.TransactionDate = DateTime.UtcNow;
                existingEntity.CurrentState = entity.CurrentState;

                _databaseService.Transactions.Update(existingEntity);

                return existingEntity;
            }
        }

        private async Task BalanceConfirmed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var savedEntity = await ProcessDatabase(entity);

            var eventModel = new
            {
                savedEntity.CorrelationId,
                savedEntity.Amount,
                savedEntity.SourceAccount,
                savedEntity.DestinationAccount,
                savedEntity.CustomerId
            };

            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSFER_INITIATED);
        }

        private async Task BalanceFailed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.CANCELED;

            var savedEntity = await ProcessDatabase(entity);
            var eventModel = new
            {
                savedEntity.CorrelationId,
                savedEntity.Amount,
                savedEntity.CustomerId
            };

            // MS Notification
            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSFER_FAILED_BALANCE);
        }

        private async Task TransactionInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var savedEntity = await ProcessDatabase(entity);

            var eventModel = new { savedEntity.CorrelationId, savedEntity.CustomerId };
            if (savedEntity.Id != 0)
            {
                await _serviceBus.Execute(eventModel, SendSubscriptionConstants.BALANCE_INITIATED);
            }
            else
            {
                await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);
            }
        }

        private async Task TransferConfirmed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.COMPLETED;

            var savedEntity = await ProcessDatabase(entity);
            var eventModel = new
            {
                savedEntity.CorrelationId,
                savedEntity.Amount,
                savedEntity.CustomerId
            };

            // MS Balance
            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSFER_CONFIRMED_BALANCE);
            // MS Notification
            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_COMPLETED);
        }

        private async Task TransferFailed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.COMPLETED;

            var savedEntity = await ProcessDatabase(entity);
            var eventModel = new
            {
                savedEntity.CorrelationId,
                savedEntity.Amount,
                savedEntity.CustomerId
            };

            // MS BALANCE
            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSFER_FAILED_BALANCE);
            // MS Notification
            await _serviceBus.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);

        }
    }
}