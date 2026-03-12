using System;
using Application.ACL;
using Application.Interfaces.ACL;

namespace Application
{
    public class AclApplicationService
    {
        private readonly IAclPspService _pspService;
        private readonly IPaymentRepository _paymentRepository;

        public AclApplicationService(IAclPspService pspService, IPaymentRepository paymentRepository)
        {
            _pspService = pspService;
            _paymentRepository = paymentRepository;
        }

        public void ProcessAndSavePayment()
        {
            Console.WriteLine("Application (ACL): Starting payment process.");
            var paymentResult = _pspService.ProcessPaymentAcl();

            if (paymentResult != null)
            {
                Console.WriteLine("Application (ACL): Received result from PSP service.");
                Console.WriteLine("Application (ACL): I can see the InternalId: " + paymentResult.InternalId);
                Console.WriteLine("Application (ACL): I can see the Amount: " + paymentResult.Amount);
                Console.WriteLine("Application (ACL): I CANNOT see the PSP-specific fields inside the metadata object.");
                // Try to access the fields (this would cause a compile error if uncommented)
                // var pspId = paymentResult.PspMetadata.PspTransactionId;

                Console.WriteLine("Application (ACL): Now, calling repository to save the payment data.");
                _paymentRepository.Save(paymentResult);
                Console.WriteLine("Application (ACL): Payment process finished.");
            }
            else
            {
                Console.WriteLine("Application (ACL): Payment processing failed.");
            }
        }
    }
}
