using SmartCart.Models;

namespace SmartCart.NUnit.Tests.Models
{
    public class ProductModelTest
    {
        private ProductModel product = null!;

        [SetUp]
        public void Setup()
        {
            product = new ProductModel();
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        [Test, Category("Price")]
        [TestCase(0)]
        [TestCase(0.0)]
        [TestCase(10)]
        [TestCase(10.99)]
        [TestCase(33)]
        [TestCase(33.33)]
        public void IsValidPrice_ValidPrice_ReturnTrue(decimal price)
        {
            // arrange

            // act
            bool result = product.IsValidPrice(price);

            // assert
            Assert.That(result, Is.True);

            // log
            TestContext.Out.WriteLine($"result: price is {(result ? "valid" : "invalid")}");
        }

        [Test, Category("Price")]
        [TestCase(-6.9)]
        [TestCase(-6)]
        [TestCase(-1)]
        [TestCase(-0.1)]
        public void IsValidPrice_InvalidPrice_ReturnFalse(decimal price)
        {
            // arrange

            // act
            bool result = product.IsValidPrice(price);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: price is {(result ? "valid" : "invalid")}");
        }
    }
}
