using OpenQA.Selenium;

namespace STV_assignment.Pages
{
    public class AlertsPage
    {
        private IWebDriver _driver;

        // Locators for the three buttons
        private By _alertButton = By.Id("alertButton");
        private By _confirmButton = By.Id("confirmButton");
        private By _promptButton = By.Id("promptButton");

        // Locator for the result text that appears after you click OK/Cancel
        private By _promptResult = By.Id("promptResult");
        private By _confirmResult = By.Id("confirmResult");

        public AlertsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoToPage()
        {
            _driver.FindElement(By.LinkText("Alerts")).Click();
        }

        // Actions to trigger the popups
        public void ClickAlertButton()
        {
            _driver.FindElement(_alertButton).Click();
        }

        public void ClickConfirmButton()
        {
            _driver.FindElement(_confirmButton).Click();
        }

        public void ClickPromptButton()
        {
            _driver.FindElement(_promptButton).Click();
        }

        // Actions to get result text from the page
        public string GetPromptResult()
        {
            return _driver.FindElement(_promptResult).Text;
        }

        public string GetConfirmResult()
        {
            return _driver.FindElement(_confirmResult).Text;
        }
    }
}