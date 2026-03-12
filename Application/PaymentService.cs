using System;
using Application.Interfaces;
using Application.PSP;

namespace Application
{
    public class PaymentService
    {
        private readonly IPspClient _pspClient;

        public PaymentService(IPspClient pspClient)
        {
            _pspClient = pspClient;
        }

        public Payment ProcessPayment()
        {
            Console.WriteLine("Application: Calling ProcessPayment.");
            var pspResponse = _pspClient.ProcessPayment();

            if (pspResponse.IsSuccess)
            {
                Console.WriteLine("Application: Mapping PSP response to application model.");
                // Corrupted Application layer: knows about PspResponse and its fields
                var payment = new Payment
                {
                    InternalId = Guid.NewGuid().ToString(),
                    Amount = pspResponse.Amount,
                    PspTransactionId = pspResponse.TransactionId
                };

                Console.WriteLine("Application: Saving payment (simulation).");
                // In a real app, this would call a repository
                return payment;
            }

            return null;
        }
    }
}
