using System;
using Application;
using Application.Interfaces;
using Application.Interfaces.ACL;
using Application.V3;
using Application.V3.Interfaces;
using Infrastructure;
using Infrastructure.V3;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Running Version 1: App does everything (corrected) ---");
        RunVersion1();
        Console.WriteLine("\n--- Version 1 finished ---\n\n");

        Console.WriteLine("--- Running Version 2: Anti-Corruption Layer (ACL) ---");
        RunVersion2();
        Console.WriteLine("\n--- Version 2 finished ---\n\n");

        Console.WriteLine("--- Running Version 3: Decoupled Persistence ---");
        RunVersion3();
        Console.WriteLine("\n--- Version 3 finished ---");
    }

    private static void RunVersion1()
    {
        IPspClient pspClient = new PspClient();
        var paymentService = new PaymentService(pspClient);
        var payment = paymentService.ProcessPayment();

        if (payment != null)
        {
            Console.WriteLine("Demo: Payment processed successfully.");
            Console.WriteLine($"  - Internal ID: {payment.InternalId}");
            Console.WriteLine($"  - PSP Transaction ID: {payment.PspTransactionId}");
        }
    }

    private static void RunVersion2()
    {
        IPspClient pspClient = new PspClient();
        IAclPspService aclPspService = new AclPspService(pspClient);
        IPaymentRepository paymentRepository = new PaymentRepository();
        var aclApplicationService = new AclApplicationService(aclPspService, paymentRepository);
        aclApplicationService.ProcessAndSavePayment();
    }

    private static void RunVersion3()
    {
        // Setup dependencies
        IPspClient pspClient = new PspClient();
        PspDataRepository pspDataRepository = new PspDataRepository();
        IThirdPartyPspService thirdPartyPspService = new ThirdPartyPspService(pspClient, pspDataRepository);
        IAppPaymentRepository appPaymentRepository = new AppPaymentRepository();
        var thirdPartyApplicationService = new ThirdPartyApplicationService(thirdPartyPspService, appPaymentRepository);

        // Run the process
        thirdPartyApplicationService.ProcessAndSavePayment();
    }
}
