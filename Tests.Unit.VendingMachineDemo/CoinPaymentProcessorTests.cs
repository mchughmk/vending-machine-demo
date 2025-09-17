using AwesomeAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendingMachineDemo;

namespace Tests.Unit.VendingMachineDemo
{
    public class CoinPaymentProcessorTests
    {
        private CoinPaymentProcessor processor;

        [SetUp]
        public void Setup()
        {
            processor = new CoinPaymentProcessor();
        }

        [Test]
        public void GetBalance_WhenNoPaymentProcessed_Expect0()
        {
            var expected = 0;

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void GetBalance_WhenPayment25Processed_Expect25()
        {
            var expected = 25;
            processor.ProcessPayment(25);

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void GetBalance_WhenTwoPayments25Processed_Expect50()
        {
            var expected = 50;
            processor.ProcessPayment(25);
            processor.ProcessPayment(25);

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void GetBalance_WhenBalance25AndPurchaseAmount25_Expect0()
        {
            var expected = 0;
            processor.ProcessPayment(25);
            processor.ProcessPurchase(25);

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void GetBalance_WhenBalance25AndPurchaseAmount50_Expect25()
        {
            var expected = 25;
            processor.ProcessPayment(25);
            processor.ProcessPurchase(50);

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void ProcessPurchase_WhenBalance50AndPurchaseAmount50_ExpectTrue()
        {
            processor.ProcessPayment(50);
            
            var actual = processor.ProcessPurchase(50);

            Assert.That(actual, Is.True);
            actual.Should().BeTrue();
        }

        [Test]
        public void ProcessPurchase_WhenBalance25AndPurchaseAmount50_ExpectTrue()
        {
            processor.ProcessPayment(25);

            var actual = processor.ProcessPurchase(50);

            Assert.That(actual, Is.False);
            actual.Should().BeFalse();
        }

        [Test]
        public void GetBalance_WhenBalance25AndPaymentCleared_Expect0()
        {
            var expected = 0;
            processor.ProcessPayment(25);
            processor.ClearPayment();

            var actual = processor.GetBalance();

            Assert.That(actual, Is.EqualTo(expected));
            actual.Should().Be(expected);
        }

        [Test]
        public void HasSufficientBalance_WhenBalance25AndPurcahaseAmount25_ExpectTrue()
        {
            processor.ProcessPayment(25);

            var actual = processor.HasSufficientBalance(25);

            Assert.That(actual, Is.True);
            actual.Should().BeTrue();
        }

        [Test]
        public void HasSufficientBalance_WhenBalance25AndPurcahaseAmount50_ExpectFalse()
        {
            processor.ProcessPayment(25);

            var actual = processor.HasSufficientBalance(50);

            Assert.That(actual, Is.False);
            actual.Should().BeFalse();
        }

        [Test]
        public void HasSufficientBalance_WhenBalance75AndPurcahaseAmount50_ExpectTrue()
        {
            processor.ProcessPayment(75);

            var actual = processor.HasSufficientBalance(50);

            Assert.That(actual, Is.True);
            actual.Should().BeTrue();
        }
    }
}
