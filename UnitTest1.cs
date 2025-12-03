using Microsoft.VisualStudio.TestTools.UnitTesting;
using CoffeeShopApp;   // IMPORTANT: Add reference to your main project

namespace CoffeeShopTests
{
    [TestClass]
    public class CoffeeShopTests

    {
        private CoffeeShop shop;

        [TestInitialize]
        public void Setup()
        {
            shop = new CoffeeShop();
        }

        [TestMethod]
        public void TotalCalculation_ShouldReturnCorrectValue()
        {
            int result = shop.CalculateTotal(2, 1);  // 2 coffees, 1 sandwich
            Assert.AreEqual(17, result);
        }

        [TestMethod]
        public void TotalCalculation_ShouldReturnZero_WhenNoItems()
        {
            int result = shop.CalculateTotal(0, 0);
            Assert.AreEqual(0, result);
        }
    }
}
