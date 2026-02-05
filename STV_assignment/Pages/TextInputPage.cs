using OpenQA.Selenium;

namespace STV_assignment.Pages
{
    public class TextInputPage
    {
        private IWebDriver _driver;

        // Locators (These match the HTML IDs on uitestingplayground.com)
        private By _inputField = By.Id("newButtonName");
        private By _updatingButton = By.Id("updatingButton");

        public TextInputPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void GoToPage()
        {
            _driver.FindElement(By.LinkText("Text Input")).Click();
        }

        // Actions
        public void EnterText(string text)
        {
            _driver.FindElement(_inputField).SendKeys(text);
        }

        public void ClickButton()
        {
            _driver.FindElement(_updatingButton).Click();
        }

        public string GetButtonText()
        {
            return _driver.FindElement(_updatingButton).Text;
        }

        public bool IsButtonDisplayed()
        {
            return _driver.FindElement(_updatingButton).Displayed;
        }
    }
}