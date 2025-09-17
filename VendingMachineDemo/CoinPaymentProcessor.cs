using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachineDemo
{
    public class CoinPaymentProcessor : IPaymentProcessor
    {
        int balance = 0;

        public void ClearPayment()
        {
            balance = 0;
        }

        public int GetBalance()
        {
            return balance;
        }

        public bool HasSufficientBalance(int requiredAmount)
        {
            return balance >= requiredAmount;
        }

        public void ProcessPayment(int paymentAmount)
        {
            balance += paymentAmount;
        }

        public bool ProcessPurchase(int purchaseAmount)
        {
            if (HasSufficientBalance(purchaseAmount))
            {
                balance -= purchaseAmount;
                return true;
            }

            return false;
        }
    }
}
