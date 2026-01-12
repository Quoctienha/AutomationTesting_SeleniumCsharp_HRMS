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
    public class LoginTest : BaseTest
    {
        public LoginTest(string browserName) : base(browserName) { }

        [Test]
        public void Test_LoginSuccessful_AsAdmin()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //login page's Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //home page after login-------------------------------------
            //get data from excel
            LoginData loginData = ExcelDataAccess.GetLoginTestData("LoginAdminTest");
            HomePage loginHomePage = loginPage.Login(loginData);
            Thread.Sleep(2000);
            //home page after's Assert          
            Assert.That(loginHomePage.GetUserRole().ToLower(), Is.EqualTo(loginData.Role.ToLower()));
            Thread.Sleep(5000);

            //Screenshot
            Console.WriteLine(loginHomePage.CaptureScreenshot($"Test_LoginSuccessful_AsAdmin_{browser}"));

        }

        [Test]
        public void Test_LoginSuccessful_AsStaff()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //login page's Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //home page after login-------------------------------------
            //get data from excel
            LoginData loginData = ExcelDataAccess.GetLoginTestData("LoginStaffTest");
            HomePage loginHomePage = loginPage.Login(loginData);
            Thread.Sleep(2000);
            //home page after's Assert          
            Assert.That(loginHomePage.GetUserRole().ToLower(), Is.EqualTo(loginData.Role.ToLower()));
            Thread.Sleep(5000);

            //Screenshot
            Console.WriteLine(loginHomePage.CaptureScreenshot($"Test_LoginSuccessful_AsStaff_{browser}"));

        }

        [Test]
        public void Test_LoginSuccessful_AsManager()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //login page's Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //home page after login-------------------------------------
            //get data from excel
            LoginData loginData = ExcelDataAccess.GetLoginTestData("LoginManagerTest");
            HomePage loginHomePage = loginPage.Login(loginData);
            Thread.Sleep(2000);
            //home page after's Assert         
            Assert.That(loginHomePage.GetUserRole().ToLower(), Is.EqualTo(loginData.Role.ToLower()));
            Thread.Sleep(5000);

            //Screenshot
            Console.WriteLine(loginHomePage.CaptureScreenshot($"Test_LoginSuccessful_AsManager_{browser}"));

        }

        [Test]
        public void Test_LoginSuccessful_AsCandidate()
        {
            //home page--------------------------------------
            HomePage homePage = new HomePage(driver);
            Thread.Sleep(2000);
            //login page-------------------------------------
            LoginPage loginPage = homePage.GoToLoginPage();
            //login page's Assert
            Assert.That(loginPage.Driver.Url, Is.EqualTo("https://sote-next-gen-hrm-front-end.vercel.app/login"));
            Thread.Sleep(1000);

            //home page after login-------------------------------------
            //get data from excel
            LoginData loginData = ExcelDataAccess.GetLoginTestData("LoginCandidateTest");
            HomePage loginHomePage = loginPage.Login(loginData);
            Thread.Sleep(2000);
            //home page after's Assert         
            Assert.That(loginHomePage.GetUserRole().ToLower(), Is.EqualTo(loginData.Role.ToLower()));
            Thread.Sleep(5000);

            //Screenshot
            Console.WriteLine(loginHomePage.CaptureScreenshot($"Test_LoginSuccessful_AsCandidate_{browser}"));

        }

        [Test]
        public void Test_GoToRegisterPage()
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
            Console.WriteLine(registerPage.CaptureScreenshot($"Test_GoToRegisterPage_{browser}"));

        }


    }
}
