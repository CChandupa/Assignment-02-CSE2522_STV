using NUnit.Framework;
using AutomationTest.Base;     
using AutomationTest.Pages;    

namespace AutomationTest.Tests 
{
    [TestFixture]   
    public class AlertsTests : TestBase
    {
        [Test(TestName = "TC004_Verify_Alert_Text")]
        public void TC004_Verify_Alert_Text()
        {
            var page = new AlertsPage(Driver);
            page.Open();

            string text = page.HandleAlert();
            Assert.That(text, Does.Contain("working day"));
        }

        [Test(TestName = "TC004_Verify_Confirm_Accept")]
        public void TC004_Verify_Confirm_Accept()
        {
            var page = new AlertsPage(Driver);
            page.Open();

            string result = page.HandleConfirm(true);
            Assert.That(result, Does.Contain("Yes"));
        }

        [Test(TestName = "TC004_Verify_Prompt")]
        public void TC004_Verify_Prompt()
        {
            var page = new AlertsPage(Driver);
            page.Open();

            string result = page.HandlePrompt("Hello", true);
            Assert.That(result, Does.Contain("Hello"));
        }
    }
}
