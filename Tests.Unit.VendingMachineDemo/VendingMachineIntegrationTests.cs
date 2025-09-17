using AwesomeAssertions;
using VendingMachineDemo;

namespace Tests.Unit.VendingMachineDemo
{
    public class VendingMachineIntegrationTests
    {
        private VendingMachine machine;

        [SetUp]
        public void Setup()
        {
            machine = new VendingMachine(new CoinPaymentProcessor());
        }

        [Test]
        public void ReleaseChange_WhenNoCoinsInserted_Expect0()
        {
            var expected = 0;

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ReleaseChange_WhenOneCoinInserted_Expect25()
        {
            var expected = 25;
            machine.InsertCoin();

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ReleaseChange_WhenTwoCoinsInserted_Expect50()
        {
            var expected = 50;
            machine.InsertCoin();
            machine.InsertCoin();

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ReleaseChange_WhenCalledConsecutively_Expect0SecondTime()
        {
            var expected = 0;
            machine.InsertCoin();
            machine.InsertCoin();
            machine.ReleaseChange();

            var actual = machine.ReleaseChange();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void BuyProduct_WhenBalance0_ExpectNoProduct()
        {
            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Null);
            actual.Should().BeNull();
        }

        [Test]
        public void BuyProduct_WhenBalance25_ExpectNoProduct()
        {
            machine.InsertCoin();

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Null);
            actual.Should().BeNull();
        }

        [Test]
        public void BuyProduct_WhenBalance50_ExpectProduct()
        {
            machine.InsertCoin();
            machine.InsertCoin();

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Not.Null);
            actual.Should().NotBeNull();
        }

        [Test]
        public void BuyProduct_WhenBalance75_ExpectProduct()
        {
            machine.InsertCoin();
            machine.InsertCoin();
            machine.InsertCoin();

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Not.Null);
            actual.Should().NotBeNull();
        }

        [Test]
        public void BuyProduct_WhenBalance50AndBoughtTwice_ExpectNoProduct()
        {
            machine.InsertCoin();
            machine.InsertCoin();
            machine.BuyProduct();

            var actual = machine.BuyProduct();

            Assert.That(actual, Is.Null);
            actual.Should().BeNull();
        }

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
            machine.InsertCoin();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenProductBoughtSuccessfully_ExpectEnjoy()
        {
            var expected = "Enjoy!";
            machine.InsertCoin();
            machine.InsertCoin();
            machine.BuyProduct();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenProductNotBoughtSuccessfully_ExpectInsufficientFunds()
        {
            var expected = "Insufficient funds";
            machine.BuyProduct();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void NotifyCustomer_WhenReleaseChangeCalled_ExpectBalance0()
        {
            var expected = "Balance: 0";
            machine.InsertCoin();
            machine.ReleaseChange();

            var actual = machine.NotifyCustomer();

            Assert.That(actual, Is.EqualTo(expected));
        }
    }
}