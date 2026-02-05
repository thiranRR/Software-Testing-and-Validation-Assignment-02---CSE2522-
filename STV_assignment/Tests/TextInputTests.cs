using STV_assignment.Tests;
using NUnit.Framework;
using STV_assignment.Pages;

namespace STV_assignment.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test]
        public void TC001_1_TextInput_Verification()
        {
            var textPage = new TextInputPage(driver);
            textPage.GoToPage();

            // Verify Page Displayed
            Assert.That(textPage.IsButtonDisplayed(), Is.True, "Button should appear on the page.");

            // Action: Enter text and click button
            string myText = "SeleniumTest";
            textPage.EnterText(myText);
            textPage.ClickButton();

            // Expected Outcome: Button text changes to the entered text
            Assert.That(textPage.GetButtonText(), Is.EqualTo(myText));
        }
    }
}