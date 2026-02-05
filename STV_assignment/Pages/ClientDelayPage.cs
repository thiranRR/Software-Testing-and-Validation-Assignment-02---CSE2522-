using OpenQA.Selenium;

namespace STV_assignment.Pages
{
    public class ClientDelayPage
    {
        private IWebDriver _driver;

        // Locators
        private By _triggerButton = By.CssSelector(".btn.btn-primary"); // The blue button
        private By _successMessage = By.ClassName("bg-success"); // The green text that appears

        public ClientDelayPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoToPage()
        {
            _driver.FindElement(By.LinkText("Client Side Delay")).Click();
        }

        public void TriggerClientDelay()
        {
            _driver.FindElement(_triggerButton).Click();
        }

        // This locator helps the Test Wait function find the text
        public By GetSuccessMessageLocator()
        {
            return _successMessage;
        }
    }
}