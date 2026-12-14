using OpenQA.Selenium;

namespace SauceDemoTests.Pages
{
    public class InventoryPage
    {
        private readonly IWebDriver _driver;

        private readonly By _addToCartBackpackBtn = By.Id("add-to-cart-sauce-labs-backpack");
        private readonly By _cartBadge = By.ClassName("shopping_cart_badge");
        private readonly By _title = By.ClassName("title");

        public InventoryPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public bool IsLoaded()
        {
            return _driver.FindElement(_title).Text.Equals("Products", System.StringComparison.OrdinalIgnoreCase);
        }

        public void AddBackpackToCart()
        {
            _driver.FindElement(_addToCartBackpackBtn).Click();
        }

        public string GetCartItemCount()
        {
            try
            {
                return _driver.FindElement(_cartBadge).Text;
            }
            catch (NoSuchElementException)
            {
                return "0";
            }
        }
    }
}