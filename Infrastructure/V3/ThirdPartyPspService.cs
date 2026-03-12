using System;
using Application.Interfaces;
using Application.V3;
using Application.V3.Interfaces;

namespace Infrastructure.V3
{
    public class ThirdPartyPspService : IThirdPartyPspService
    {
        private readonly IPspClient _pspClient;
        private readonly PspDataRepository _pspDataRepository;

        public ThirdPartyPspService(IPspClient pspClient, PspDataRepository pspDataRepository)
        {
            _pspClient = pspClient;
            _pspDataRepository = pspDataRepository;
        }

        public ThirdPartyPaymentResult ProcessPayment()
        {
            Console.WriteLine("Infrastructure (V3 - PSP Service): Calling external PSP.");
            var pspResponse = _pspClient.ProcessPayment();

            if (pspResponse.IsSuccess)
            {
                // Decoupled persistence: Save PSP data immediately
                Console.WriteLine("Infrastructure (V3 - PSP Service): PSP call successful. Saving PSP data now.");
                _pspDataRepository.SavePspResponse(pspResponse);

                // Return a simple result to the application layer
                Console.WriteLine("Infrastructure (V3 - PSP Service): Returning simple result to Application.");
                return new ThirdPartyPaymentResult
                {
                    IsSuccess = true,
                    ApplicationTransactionId = Guid.NewGuid().ToString() // This could be a correlation ID
                };
            }

            Console.WriteLine("Infrastructure (V3 - PSP Service): PSP call failed. Not saving PSP data.");
            return new ThirdPartyPaymentResult { IsSuccess = false };
        }
    }
}
