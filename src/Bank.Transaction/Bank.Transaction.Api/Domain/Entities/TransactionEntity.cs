namespace Bank.Transaction.Api.Domain.Entities
{
    public class TransactionEntity
    {
        public decimal Amount { get; set; }
        public string CorrelationId { get; set; } = null!;
        public string CurrentState { get; set; } = null!;
        public int CustomerId { get; set; }
        public string DestinationAccount { get; set; } = null!;
        public int Id { get; set; }
        public string SourceAccount { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
    }
}