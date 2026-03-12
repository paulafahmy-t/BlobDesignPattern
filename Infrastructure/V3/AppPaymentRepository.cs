using System;
using Application.V3;
using Application.V3.Interfaces;

namespace Infrastructure.V3
{
    public class AppPaymentRepository : IAppPaymentRepository
    {
        public void Save(AppPayment payment)
        {
            Console.WriteLine("Infrastructure (V3 - App Repo): Saving application payment to its own table.");
            Console.WriteLine($"  - Saving ApplicationTransactionId: {payment.ApplicationTransactionId}");
            Console.WriteLine($"  - Saving Amount: {payment.Amount}");
            Console.WriteLine("Infrastructure (V3 - App Repo): Saved to App table (simulation).");
        }
    }
}
