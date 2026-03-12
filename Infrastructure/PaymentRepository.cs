using System;
using Application.ACL;
using Application.Interfaces.ACL;
using Infrastructure.ACL;

namespace Infrastructure
{
    public class PaymentRepository : IPaymentRepository
    {
        public void Save(AclPaymentResult paymentResult)
        {
            Console.WriteLine("Infrastructure (Repository): Received request to save payment.");

            // The magic happens here: casting the marker interface back to the concrete type.
            if (paymentResult.PspMetadata is PspMetadata metadata)
            {
                Console.WriteLine("Infrastructure (Repository): Successfully cast IPspMetadata to concrete PspMetadata.");
                Console.WriteLine("Infrastructure (Repository): Mapping to database model (simulation).");
                Console.WriteLine($"  - Saving Internal ID: {paymentResult.InternalId}");
                Console.WriteLine($"  - Saving Amount: {paymentResult.Amount}");
                Console.WriteLine($"  - Saving PSP Transaction ID from metadata: {metadata.PspTransactionId}");
                Console.WriteLine($"  - Saving PSP Specific Field from metadata: {metadata.PspSpecificField1}");
                Console.WriteLine("Infrastructure (Repository): Payment saved to database (simulation).");
            }
            else
            {
                Console.WriteLine("Infrastructure (Repository): Could not cast IPspMetadata. Saving only application data.");
                Console.WriteLine($"  - Saving Internal ID: {paymentResult.InternalId}");
                Console.WriteLine($"  - Saving Amount: {paymentResult.Amount}");
            }
        }
    }
}
