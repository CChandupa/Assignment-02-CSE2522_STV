using NUnit.Framework;
using AutomationTest.Base;      
using AutomationTest.Pages;     

namespace AutomationTest.Tests  
{
    [TestFixture]   
    public class ClientSideDelayTests : TestBase
    {
        [Test(TestName = "TC003_Verify_Client_Side_Delay")]
        public void TC003_Verify_Client_Side_Delay()
        {
            var page = new ClientSideDelayPage(Driver);

            page.Open();
            page.ClickAndWaitForResult();

            Assert.That(page.IsResultDisplayed(), Is.True,
                "Result message was not displayed after client-side delay");
        }
    }
}
