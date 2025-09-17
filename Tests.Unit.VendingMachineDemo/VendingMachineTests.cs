using AwesomeAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendingMachineDemo;

namespace Tests.Unit.VendingMachineDemo
{
    public class VendingMachineTests
    {
        private VendingMachine machine;
        private IPaymentProcessor paymentProcessor;

        [SetUp]
        public void Setup()
        {
            paymentProcessor = Substitute.For<IPaymentProcessor>();
            machine = new VendingMachine(paymentProcessor);
        }

        [Test]
        public void ReleaseChange_WhenNoCoinsInserted_Expect0()
        {
            var expected = 0;

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void ReleaseChange_WhenPositiveBalance_ExpectBalanceValue()
        {
            var expected = 25;
            paymentProcessor.GetBalance().Returns(25);

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        // Test was previously called ReleaseChange_WhenCalledConsecutively_Expect0SecondTime
        [Test]
        public void ReleaseChange_WhenCalled_ExpectClearPayment()
        {
            machine.ReleaseChange();

            paymentProcessor.Received().ClearPayment();
        }

        // Test was previously called BuyProduct_WhenBalance0_ExpectNoProduct
        [Test]
        public void BuyProduct_WhenInsufficientBalance_ExpectNoProduct()
        {
            paymentProcessor.HasSufficientBalance(50).Returns(false);

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Null);
        }

        [Test]
        public void BuyProduct_WhenHasSuffientBalance_ExpectProduct()
        {
            paymentProcessor.HasSufficientBalance(50).Returns(true);

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Not.Null);
        }

        // Removed in favor of tests that confirm BuyProduct calls
        // paymentProcessor.ProcessPurchase. We rely on the dependency
        // to properly manage the reduction of the balance instead.
        //
        //[Test]
        //public void BuyProduct_WhenBalance50AndBoughtTwice_ExpectNoProduct()
        //{
        //    machine.InsertCoin();
        //    machine.InsertCoin();
        //    machine.BuyProduct();

        //    var actual = machine.BuyProduct();

        //    Assert.That(actual, Is.Null);
        //}

        [Test]
        public void NotifyCustomer_WhenNoMoneyInserted_ExpectBalance0()
        {
            var expected = "Balance: 0";

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenOneCoinInserted_ExpectBalance25()
        {
            var expected = "Balance: 25";
            paymentProcessor.GetBalance().Returns(25);
            machine.InsertCoin();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenProductBoughtSuccessfully_ExpectEnjoy()
        {
            var expected = "Enjoy!";
            paymentProcessor.HasSufficientBalance(50).Returns(true);
            machine.BuyProduct();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenProductNotBoughtSuccessfully_ExpectInsufficientFunds()
        {
            var expected = "Insufficient funds";
            paymentProcessor.HasSufficientBalance(50).Returns(false);
            machine.BuyProduct();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenReleaseChangeCalled_ExpectBalance0()
        {
            var expected = "Balance: 0";
            paymentProcessor.GetBalance().Returns(25, 0); // Returns 25 first time, 0 every time after
            machine.ReleaseChange();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void InsertCoin_WhenCalled_ProcessesPayment25()
        {
            machine.InsertCoin();

            paymentProcessor.Received().ProcessPayment(25);
        }

        [Test]
        public void BuyProduct_WhenSufficientBalance_ExpectProcessPurchase50()
        {
            paymentProcessor.HasSufficientBalance(50).Returns(true);

            machine.BuyProduct();

            paymentProcessor.Received().ProcessPurchase(50);
        }

        [Test]
        public void BuyProduct_WhenInsufficientBalance_ExpectDoesNotProcessPurchase()
        {
            paymentProcessor.HasSufficientBalance(50).Returns(false);

            machine.BuyProduct();

            paymentProcessor.DidNotReceive().ProcessPurchase(Arg.Any<int>());
        }
    }
}
