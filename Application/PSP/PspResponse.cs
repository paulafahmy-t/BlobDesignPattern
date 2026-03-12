namespace Application.PSP
{
    public class PspResponse
    {
        public string? TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string? PspSpecificField1 { get; set; }
        public bool IsSuccess { get; set; }
    }
}
