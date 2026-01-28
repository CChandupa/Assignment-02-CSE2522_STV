using NUnit.Framework;
using AutomationTest.Base;
using AutomationTest.Pages;

namespace AutomationTest.Tests
{
    [TestFixture]
    public class TextInputTests : TestBase
    {
        private TextInputPage textInputPage;

        [SetUp]
        public void Setup()
        {
            textInputPage = new TextInputPage(Driver);
        }

        [Test(TestName = "TC001_1_Text_Input_Verification")]
        public void TC001_1_TextInput_Verification()
        {
            // Step 1: Open Text Input page
            textInputPage.OpenTextInputPage();

            // Step 2: Verify UI elements
            Assert.That(textInputPage.IsTextBoxDisplayed(),
                "Text box is not displayed");

            Assert.That(textInputPage.IsButtonDisplayed(),
                "Button is not displayed");

            // Step 3: Enter text and click button
            string testText = "Hello Selenium";
            textInputPage.EnterText(testText);
            textInputPage.ClickButton();

            // Step 4: Verify button text
            Assert.That(
                textInputPage.GetButtonText(),
                Is.EqualTo(testText),
                "Button text did not update correctly"
            );
        }
    }
}
