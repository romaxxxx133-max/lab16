namespace lab16
{
    public interface IPaymentService
    {
        string Pay(string cardType, double amount);
    }
}