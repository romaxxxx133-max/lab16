namespace lab16
{
    public class MobilePaymentService : IPaymentService
    {
        public string Pay(string cardType, double amount)
        {
            return $"Поповнення мобільного на суму {amount} грн виконано через {cardType}";
        }
    }
}