using Group13_AutomationTesting.src.PageObject;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.Test
{
    [TestFixture("Chrome")]
    [TestFixture("Edge")]
    public class HomeTest : BaseTest
    {
        public HomeTest(string browserName) : base(browserName) { }

        [Test]
        public void Test_GoToLoginPage()
        {
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            homePage.GoToLoginPage();
            Thread.Sleep(2000);
            //Assert
            Assert.That(homePage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Console.WriteLine(homePage.CaptureScreenshot("Test_GoToLoginPage"));

        }
    }
}
