using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemoTests.Pages;
using TechTalk.SpecFlow;

namespace SauceDemoTests.StepDefinitions
{
    [Binding]
    public class AddToCartSteps
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;

        [BeforeScenario]
        public void Setup()
        {
            var options = new ChromeOptions();

            // Вимикаємо вікно пропонування зберегти пароль
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);

            // Вимикаємо перевірку паролів на витік (Password Leak Detection)
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            _driver = new ChromeDriver(options);
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);

            _loginPage = new LoginPage(_driver);
            _inventoryPage = new InventoryPage(_driver);
        }

        [Given(@"Користувач відкриває сторінку входу SauceDemo")]
        public void GivenКористувачВідкриваєСторінкуВходу()
        {
            _loginPage.Open();
        }

        [When(@"Користувач вводить логін ""(.*)"" та пароль ""(.*)""")]
        public void WhenКористувачВводитьЛогінТаПароль(string username, string password)
        {
            _loginPage.EnterUsername(username);
            System.Threading.Thread.Sleep(1000);
            _loginPage.EnterPassword(password);
            System.Threading.Thread.Sleep(1000);
        }

        [When(@"Натискає кнопку ""Login""")]
        public void WhenНатискаєКнопкуLogin()
        {
            _loginPage.ClickLogin();
            System.Threading.Thread.Sleep(1000);
        }

        [Then(@"Відкривається сторінка каталогу товарів")]
        public void ThenВідкриваєтьсяСторінкаКаталогуТоварів()
        {
            Assert.That(_inventoryPage.IsLoaded(), Is.True, "Сторінка каталогу не відкрилася!");
        }

        [When(@"Користувач додає товар ""(.*)"" у кошик")]
        public void WhenКористувачДодаєТоварУКошик(string productName)
        {
            _inventoryPage.AddBackpackToCart();
            System.Threading.Thread.Sleep(1000);
        }

        [Then(@"Лічильник кошика відображає ""(.*)""")]
        public void ThenЛічильникКошикаВідображає(string expectedCount)
        {
            string actualCount = _inventoryPage.GetCartItemCount();
            Assert.That(actualCount, Is.EqualTo(expectedCount), "Кількість товарів у кошику не відповідає очікуваній.");
            System.Threading.Thread.Sleep(1000);
        }

        [AfterScenario]
        public void TearDown()
        {
            _driver?.Quit();
            _driver?.Dispose();
        }
    }
}