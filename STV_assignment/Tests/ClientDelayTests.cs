using NUnit.Framework;
using STV_assignment.Pages;
using OpenQA.Selenium.Support.UI; // Required for WebDriverWait
using System;
using STV_assignment.Tests;

namespace STV_assignment.Tests
{
    [TestFixture]
    public class ClientDelayTests : BaseTest
    {
        [Test]
        public void TC003_1_ClientSideDelay_Verification()
        {
            var delayPage = new ClientDelayPage(driver);
            delayPage.GoToPage();

            // Trigger the delay
            delayPage.TriggerClientDelay();

            // WAITER: Wait up to 20 seconds for the success message to appear
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            var successElement = wait.Until(d => d.FindElement(delayPage.GetSuccessMessageLocator()));

            // Expected Outcome: Verify the text matches
            Assert.That(successElement.Text, Does.Contain("Data calculated on the client side"));
        }
    }
}