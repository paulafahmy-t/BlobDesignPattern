using Application.Interfaces.ACL;

namespace Application.ACL
{
    public class AclPaymentResult
    {
        public string? InternalId { get; set; }
        public decimal Amount { get; set; }
        public IPspMetadata? PspMetadata { get; set; }
    }
}
