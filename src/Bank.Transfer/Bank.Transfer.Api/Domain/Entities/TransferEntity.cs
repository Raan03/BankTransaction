namespace Bank.Transfer.Api.Domain.Entities
{
    public class TransferEntity
    {
        public int Id { get; set; }
        public string CorrelationId { get; set; } = null!;
        public DateTime TransferDate { get; set; }
        public string CurrentState { get; set; } = null!;
        public decimal Amount { get; set; }
        public string SourceAccount { get; set; } = null!;
        public string DestinationAccount { get; set; } = null!;
        public int CustomerId { get; set; }
    }
}