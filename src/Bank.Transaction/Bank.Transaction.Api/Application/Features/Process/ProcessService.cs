using Bank.Transaction.Api.Domain.Constants;

namespace Bank.Transaction.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        public ProcessService()
        {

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

        private async Task BalanceConfirmed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task TransactionInitiated(string message)
        {
            throw new NotImplementedException();
        }

        private async Task BalanceFailed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task TransferFailed(string message)
        {
            throw new NotImplementedException();
        }

        private async Task TransferConfirmed(string message)
        {
            throw new NotImplementedException();
        }
    }
}
