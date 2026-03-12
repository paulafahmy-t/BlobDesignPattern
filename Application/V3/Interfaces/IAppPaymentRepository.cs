using Application.V3;

namespace Application.V3.Interfaces
{
    public interface IAppPaymentRepository
    {
        void Save(AppPayment payment);
    }
}
