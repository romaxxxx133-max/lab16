namespace lab16
{
    public class PaymentMediator : IPaymentMediator
    {
        private IPaymentService utilityService;
        private IPaymentService mobileService;
        private IPaymentService internetService;

        public PaymentMediator()
        {
            utilityService = new UtilityPaymentService();
            mobileService = new MobilePaymentService();
            internetService = new InternetPaymentService();
        }

        public string ProcessPayment(string cardType, string paymentType, double amount)
        {
            if (paymentType == "Комунальні послуги")
                return utilityService.Pay(cardType, amount);

            if (paymentType == "Мобільний зв'язок")
                return mobileService.Pay(cardType, amount);

            if (paymentType == "Інтернет")
                return internetService.Pay(cardType, amount);

            return "Помилка оплати";
        }
    }
}