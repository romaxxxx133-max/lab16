namespace lab16
{
    public interface IPaymentMediator
    {
        string ProcessPayment(string cardType, string paymentType, double amount);
    }
}