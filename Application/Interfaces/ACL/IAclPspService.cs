using Application.ACL;

namespace Application.Interfaces.ACL
{
    public interface IAclPspService
    {
        AclPaymentResult ProcessPaymentAcl();
    }
}
