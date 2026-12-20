namespace Bank.Gateway.Api.Application.Models
{
    public class EndpointModel
    {
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; } = null!;
        public string Destination { get; set; } = null!;
    }
}
