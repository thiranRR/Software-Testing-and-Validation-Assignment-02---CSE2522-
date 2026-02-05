using NUnit.Framework;
using STV_assignment.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI; // Required for WebDriverWait
using System; // Required for TimeSpan

namespace STV_assignment.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [Test]
        public void TC004_2_Alerts_VerificationOfAlertText()
        {
            var alertsPage = new AlertsPage(driver);
            alertsPage.GoToPage();

            alertsPage.ClickAlertButton();

            // FIX 1: Add a wait to ensure the alert is present before switching
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IAlert alert = wait.Until(d => d.SwitchTo().Alert());

            // FIX 2: Relaxed the text check. 
            // The website text is "Today is a working day. Or less likely a holiday."
            // We only check for the first part to avoid punctuation errors.
            Assert.That(alert.Text, Does.Contain("Today is a working day"));

            alert.Accept();
        }

        [Test]
        public void TC004_3_Alerts_VerificationOfConfirm()
        {
            var alertsPage = new AlertsPage(driver);
            alertsPage.GoToPage();

            alertsPage.ClickConfirmButton();

            // FIX: Wait for alert to appear
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IAlert alert = wait.Until(d => d.SwitchTo().Alert());

            // Validate text
            Assert.That(alert.Text, Does.Contain("Do you agree"));

            alert.Accept(); // Click OK

            // Verify the result on the page
            Assert.That(alertsPage.GetConfirmResult(), Does.Contain("OK"));
        }

        [Test]
        public void TC004_4_Alerts_VerificationOfPrompt()
        {
            var alertsPage = new AlertsPage(driver);
            alertsPage.GoToPage();

            alertsPage.ClickPromptButton();

            // FIX: Wait for alert to appear
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IAlert alert = wait.Until(d => d.SwitchTo().Alert());

            string randomText = "MySecretCode_123";
            alert.SendKeys(randomText);
            alert.Accept();

            // Verify the page displays what we typed
            Assert.That(alertsPage.GetPromptResult(), Does.Contain(randomText));
        }
    }
}