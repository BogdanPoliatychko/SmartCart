using SmartCart.Models;

namespace SmartCart.NUnit.Tests.Models
{
    public class MarketModelTest
    {
        private MarketModel market = null!;

        [SetUp]
        public void Setup()
        {
            market = new MarketModel();
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        [Test, Category("Rating")]
        [TestCase(0)]
        [TestCase(0.0)]
        [TestCase(3)]
        [TestCase(3.7)]
        [TestCase(5)]
        [TestCase(5.0)]
        public void IsValidRating_ValidRating_ReturnTrue(double price)
        {
            // arrange

            // act
            bool result = market.IsValidRating(price);

            // assert
            Assert.That(result, Is.True);

            // log
            TestContext.Out.WriteLine($"result: market is {(result ? "valid" : "invalid")}");
        }

        [Test, Category("Rating")]
        [TestCase(-2.4)]
        [TestCase(-2)]
        [TestCase(5.1)]
        [TestCase(6)]
        public void IsValidRating_InvalidRating_ReturnFalse(double price)
        {
            // arrange

            // act
            bool result = market.IsValidRating(price);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: market is {(result ? "valid" : "invalid")}");
        }
    }
}
