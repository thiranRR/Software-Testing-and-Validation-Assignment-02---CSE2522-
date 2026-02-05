using OpenQA.Selenium;

namespace Assignment02.Pages
{
    public class SampleAppPage
    {
        private IWebDriver _driver;

        // Locators
        private By _userNameField = By.Name("UserName");
        private By _passwordField = By.Name("Password");
        private By _loginButton = By.Id("login");
        private By _loginStatus = By.Id("loginstatus");

        public SampleAppPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoToPage()
        {
            _driver.FindElement(By.LinkText("Sample App")).Click();
        }

        // Actions
        public void Login(string user, string pass)
        {
            _driver.FindElement(_userNameField).SendKeys(user);
            _driver.FindElement(_passwordField).SendKeys(pass);
            _driver.FindElement(_loginButton).Click();
        }

        public string GetLoginStatus()
        {
            return _driver.FindElement(_loginStatus).Text;
        }

        public bool IsPageLoaded()
        {
            return _driver.FindElement(_loginButton).Displayed;
        }
    }
}