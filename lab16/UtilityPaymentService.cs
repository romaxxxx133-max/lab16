namespace lab16
{
    public class UtilityPaymentService : IPaymentService
    {
        public string Pay(string cardType, double amount)
        {
            return $"Оплата комунальних послуг на суму {amount} грн виконана через {cardType}";
        }
    }
}