using Application.ACL;

namespace Application.Interfaces.ACL
{
    public interface IPaymentRepository
    {
        void Save(AclPaymentResult paymentResult);
    }
}
