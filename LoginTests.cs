using Microsoft.VisualStudio.TestTools.UnitTesting;
using CoffeeShopApp;

namespace CoffeeShopTests
{
    [TestClass]
    public class LoginTests
    {
        private Login login;

        [TestInitialize]
        public void Setup()
        {
            login = new Login();
        }

        [TestMethod]
        public void Authenticate_ShouldReturnTrue_ForValidCredentials()
        {
            Assert.IsTrue(login.Authenticate("admin", "1234"));
        }

        [TestMethod]
        public void Authenticate_ShouldReturnFalse_ForWrongUsername()
        {
            Assert.IsFalse(login.Authenticate("user", "1234"));
        }

        [TestMethod]
        public void Authenticate_ShouldReturnFalse_ForWrongPassword()
        {
            Assert.IsFalse(login.Authenticate("admin", "wrong"));
        }

        [TestMethod]
        public void Authenticate_ShouldReturnFalse_ForEmptyFields()
        {
            Assert.IsFalse(login.Authenticate("", ""));
        }
    }
}
