using System;
using Application.Interfaces;
using Application.PSP;

namespace Infrastructure
{
    public class PspClient : IPspClient
    {
        public PspResponse ProcessPayment()
        {
            Console.WriteLine("Infrastructure: Calling external PSP.");
            // Simulate a call to a PSP
            return new PspResponse
            {
                TransactionId = Guid.NewGuid().ToString(),
                Amount = 100.0m,
                PspSpecificField1 = "SomePspValue",
                IsSuccess = true
            };
        }
    }
}
