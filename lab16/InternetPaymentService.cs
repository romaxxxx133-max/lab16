namespace lab16
{
    public class InternetPaymentService : IPaymentService
    {
        public string Pay(string cardType, double amount)
        {
            return $"Оплата інтернету на суму {amount} грн виконана через {cardType}";
        }
    }
}