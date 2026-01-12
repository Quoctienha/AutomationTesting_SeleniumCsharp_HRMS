using Group13_AutomationTesting.src.PageObject;
using Group13_AutomationTesting.src.TestDataAccess;
using NUnit.Framework;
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
    public class RegisterTest : BaseTest
    {
        public RegisterTest(string browserName) : base(browserName) { }

        [Test]
        public void Test_Register_AllVaildInput()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //register page----------------------------------
            RegisterPage registerPage = loginPage.GoToRegisterPage();
            Assert.That(registerPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/register"));
            Thread.Sleep(2000);
            //Screenshot
            Console.WriteLine(registerPage.CaptureScreenshot($"Test_Register_AllVaildInput_{browser}_1"));

            //login page after register----------------------------------      
            RegisterData registerData = ExcelDataAccess.GetRegisterTestData($"Register{browser}Test");
            LoginPage loginPageAfterRegister = registerPage.Register(registerData);
            Thread.Sleep(2000);
            //Assert
            Assert.That(loginPageAfterRegister.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            //Screenshot
            Console.WriteLine(loginPageAfterRegister.CaptureScreenshot($"Test_Register_AllVaildInput_{browser}_2"));
            

        }

        [Test]
        public void Test_UnRegister_EmailExsist()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //register page----------------------------------
            RegisterPage registerPage = loginPage.GoToRegisterPage();
            Assert.That(registerPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/register"));
            Thread.Sleep(2000);
            //Screenshot
            Console.WriteLine(registerPage.CaptureScreenshot($"Test_UnRegister_EmailExsist_{browser}_1"));

            //login page after register----------------------------------      
            RegisterData registerData = ExcelDataAccess.GetRegisterTestData($"Register{browser}Test_EmailExsist");
            LoginPage loginPageAfterRegister = registerPage.Register(registerData);
            Thread.Sleep(2000);
            //Assert
            Assert.That(registerPage.IsAlertEqualTo("Email already exists"), Is.True);
            
            //Screenshot
            Console.WriteLine(loginPageAfterRegister.CaptureScreenshot($"Test_UnRegister_EmailExsist_{browser}_2"));


        }
    }
}
