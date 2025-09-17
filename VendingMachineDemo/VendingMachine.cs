namespace VendingMachineDemo
{
    public class VendingMachine
    {
        private IPaymentProcessor paymentProcessor;
        string message = "Balance: 0";

        public VendingMachine(IPaymentProcessor processor)
        {
            paymentProcessor = processor;
        }

        public int ReleaseChange()
        {
            int currentBalance = paymentProcessor.GetBalance();
            paymentProcessor.ClearPayment();
            message = $"Balance: {paymentProcessor.GetBalance()}";
            return currentBalance;
        }

        public void InsertCoin()
        {
            paymentProcessor.ProcessPayment(25);
            message = $"Balance: {paymentProcessor.GetBalance()}";
        }

        public object? BuyProduct()
        {
            if (paymentProcessor.HasSufficientBalance(50))
            {
                paymentProcessor.ProcessPurchase(50);
                message = "Enjoy!";
                return new object();
            }

            message = "Insufficient funds";
            return null;
        }

        public string NotifyCustomer()
        {
            return message;
        }
    }
}
