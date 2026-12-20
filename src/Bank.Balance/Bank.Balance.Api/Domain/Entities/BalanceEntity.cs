namespace Bank.Balance.Api.Domain.Entities
{
    public class BalanceEntity
    {
        public int Id { get; set; }
        public string CorrelationId { get; set; } = null!;
        public DateTime BalanceDate { get; set; }
        public string CurrentState { get; set; } = null!;
        public int CustomerId { get; set; }
    }
}