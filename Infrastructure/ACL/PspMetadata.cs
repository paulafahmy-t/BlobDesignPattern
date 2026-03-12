using Application.Interfaces.ACL;
using Application.PSP;

namespace Infrastructure.ACL
{
    public class PspMetadata : IPspMetadata
    {
        // This class holds the PSP-specific data.
        // The Application layer is unaware of these properties.
        public string? PspTransactionId { get; }
        public string? PspSpecificField1 { get; }

        public PspMetadata(PspResponse pspResponse)
        {
            PspTransactionId = pspResponse.TransactionId;
            PspSpecificField1 = pspResponse.PspSpecificField1;
        }
    }
}
