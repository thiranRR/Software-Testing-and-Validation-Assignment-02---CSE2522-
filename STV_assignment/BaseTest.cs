using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace STV_assignment.Tests
{
    public class BaseTest
    {
        // FIX: Add "= null!;" to satisfy the compiler warning CS8618
        protected IWebDriver driver = null!;

        [SetUp] // Runs before every test method
        public void Setup()
        {
            driver = new ChromeDriver();

            // Wait up to 10 seconds for elements to appear (Fixes "NoSuchElement" error)
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://uitestingplayground.com/");
        }

        [TearDown] // Runs after every test method to clean up
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}