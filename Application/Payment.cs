namespace Application
{
    public class Payment
    {
        public string? InternalId { get; set; }
        public decimal Amount { get; set; }
        public string? PspTransactionId { get; set; }
    }
}
