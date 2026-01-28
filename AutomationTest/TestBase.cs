using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AutomationTest.Base   
{
    public class TestBase
    {
        protected IWebDriver Driver;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--remote-allow-origins=*");     // needed for Chrome 144+
            options.AddArgument("--ignore-certificate-errors"); // allow unsafe HTTPS
            options.AddArgument("--allow-insecure-localhost");  // optional

            Driver = new ChromeDriver(options);
            Driver.Manage().Window.Maximize();
            Driver.Navigate().GoToUrl("https://uitestingplayground.com/");
        }

        [TearDown]
        public void TearDown()
        {
            Driver.Quit();
        }
    }
}
