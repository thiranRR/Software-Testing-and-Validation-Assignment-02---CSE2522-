using Assignment02.Pages;
using STV_assignment.Tests;
using NUnit.Framework;
using STV_assignment.Pages;

namespace STV_assignment.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [Test]
        public void TC002_1_SampleApp_VerificationOfPage()
        {
            var appPage = new SampleAppPage(driver);
            appPage.GoToPage();

            // Check if page loaded by verifying the login button is visible
            Assert.That(appPage.IsPageLoaded(), Is.True, "Sample App page login elements should be displayed.");
        }

        [Test]
        public void TC002_2_SampleApp_SuccessfulLogin()
        {
            var appPage = new SampleAppPage(driver);
            appPage.GoToPage();

            // "pwd" is the universal valid password for this site
            appPage.Login("AnyUser", "pwd");

            // Expected Outcome: Welcome message appears
            Assert.That(appPage.GetLoginStatus(), Does.Contain("Welcome, AnyUser!"));
        }

        [Test]
        public void TC002_3_SampleApp_UnsuccessfulLogin()
        {
            var appPage = new SampleAppPage(driver);
            appPage.GoToPage();
            appPage.Login("AnyUser", "WrongPass");

            // Expected Outcome: Invalid password message appears
            Assert.That(appPage.GetLoginStatus(), Does.Contain("Invalid username/password"));
        }
    }
}