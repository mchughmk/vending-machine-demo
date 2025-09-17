namespace VendingMachineDemo
{
    public interface IPaymentProcessor
    {
        void ClearPayment();
        int GetBalance();
        bool HasSufficientBalance(int requiredAmount);
        void ProcessPayment(int paymentAmount);
        bool ProcessPurchase(int purchaseAmount);
    }
}