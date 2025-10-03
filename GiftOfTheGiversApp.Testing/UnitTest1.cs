using Microsoft.VisualStudio.TestTools.UnitTesting;
using GiftOfTheGiversApp.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GiftOfTheGiversApp.Testing 
{
    [TestClass]
    public class HomeControllerTests
    {
        [TestMethod]
        public void Index_Returns_ViewResult()
        {
            // Arrange
            var controller = new HomeController();

            // Act
            var result = controller.Index();

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }
    }
}
