using NUnit.Framework;
using AutomationTest.Base;     
using AutomationTest.Pages;   

namespace AutomationTest.Tests 
{
    [TestFixture]   
    public class SampleAppTests : TestBase
    {
        private SampleAppPage sampleApp;

        [SetUp]
        public void Setup()
        {
            // Use Driver from TestBase (ChromeOptions already applied)
            sampleApp = new SampleAppPage(Driver);
        }

        [Test(TestName = "TC002_Verify_Sample_App_Login")]
        public void TC002_Verify_Sample_App_Login()
        {
            sampleApp.Open();
            sampleApp.Login("admin", "pwd");

            Assert.That(
                sampleApp.GetMessage(),
                Does.Contain("Welcome"),
                "Login welcome message was not displayed"
            );
        }

        // TearDown handled by TestBase
    }
}
