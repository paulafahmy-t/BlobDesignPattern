using Application.PSP;

namespace Application.Interfaces
{
    public interface IPspClient
    {
        PspResponse ProcessPayment();
    }
}
