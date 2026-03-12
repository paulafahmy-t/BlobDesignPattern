using System;
using Application.V3.Interfaces;

namespace Application.V3
{
    public class ThirdPartyApplicationService
    {
        private readonly IThirdPartyPspService _pspService;
        private readonly IAppPaymentRepository _appPaymentRepository;

        public ThirdPartyApplicationService(IThirdPartyPspService pspService, IAppPaymentRepository appPaymentRepository)
        {
            _pspService = pspService;
            _appPaymentRepository = appPaymentRepository;
        }

        public void ProcessAndSavePayment()
        {
            Console.WriteLine("Application (V3): Starting payment process.");
            var result = _pspService.ProcessPayment();

            if (result.IsSuccess)
            {
                Console.WriteLine("Application (V3): Received success from PSP service.");
                Console.WriteLine("Application (V3): I only know about my own transaction ID: " + result.ApplicationTransactionId);
                Console.WriteLine("Application (V3): I have no knowledge of any PSP-specific data.");
                
                // The application is now responsible for saving its own data.
                var appPayment = new AppPayment
                {
                    ApplicationTransactionId = result.ApplicationTransactionId,
                    Amount = 100.0m // In a real app, this would come from the request
                };

                Console.WriteLine("Application (V3): Calling app repository to save my own payment data.");
                _appPaymentRepository.Save(appPayment);
                Console.WriteLine("Application (V3): Payment process finished.");
            }
            else
            {
                Console.WriteLine("Application (V3): Payment processing failed.");
            }
        }
    }
}
