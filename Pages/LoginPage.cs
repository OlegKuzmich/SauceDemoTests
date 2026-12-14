using OpenQA.Selenium;

namespace SauceDemoTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;

        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.Id("login-button");

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void Open()
        {
            _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        }

        public void EnterUsername(string username)
        {
            _driver.FindElement(_usernameInput).Clear();
            _driver.FindElement(_usernameInput).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            _driver.FindElement(_passwordInput).Clear();
            _driver.FindElement(_passwordInput).SendKeys(password);
        }

        public void ClickLogin()
        {
            _driver.FindElement(_loginButton).Click();
        }
    }
}