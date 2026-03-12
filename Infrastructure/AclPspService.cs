using System;
using Application.ACL;
using Application.Interfaces;
using Application.Interfaces.ACL;
using Infrastructure.ACL;

namespace Infrastructure
{
    public class AclPspService : IAclPspService
    {
        private readonly IPspClient _pspClient;

        public AclPspService(IPspClient pspClient)
        {
            _pspClient = pspClient;
        }

        public AclPaymentResult ProcessPaymentAcl()
        {
            Console.WriteLine("Infrastructure (ACL): Calling external PSP.");
            var pspResponse = _pspClient.ProcessPayment();

            if (pspResponse.IsSuccess)
            {
                Console.WriteLine("Infrastructure (ACL): Wrapping PSP response in private metadata.");
                var paymentResult = new AclPaymentResult
                {
                    InternalId = Guid.NewGuid().ToString(),
                    Amount = pspResponse.Amount,
                    PspMetadata = new PspMetadata(pspResponse) // Encapsulating PSP data
                };
                return paymentResult;
            }

            return null;
        }
    }
}
