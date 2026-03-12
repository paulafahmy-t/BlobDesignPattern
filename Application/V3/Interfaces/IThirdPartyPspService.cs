using Application.V3;

namespace Application.V3.Interfaces
{
    public interface IThirdPartyPspService
    {
        ThirdPartyPaymentResult ProcessPayment();
    }
}
