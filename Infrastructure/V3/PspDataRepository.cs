using System;
using Application.PSP;

namespace Infrastructure.V3
{
    public class PspDataRepository
    {
        public void SavePspResponse(PspResponse response)
        {
            Console.WriteLine("Infrastructure (V3 - PSP Repo): Saving raw PSP response to its own table.");
            Console.WriteLine($"  - Saving PspTransactionId: {response.TransactionId}");
            Console.WriteLine($"  - Saving PspSpecificField1: {response.PspSpecificField1}");
            Console.WriteLine($"  - Saving Amount: {response.Amount}");
            Console.WriteLine("Infrastructure (V3 - PSP Repo): Saved to PSP table (simulation).");
        }
    }
}
