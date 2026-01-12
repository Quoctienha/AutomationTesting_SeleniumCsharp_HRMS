using Group13_AutomationTesting.src.TestDataAccess;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.PageObject
{
    public class LoginPage : BasePage
    {
        [FindsBy(How = How.Id, Using = "login_email")]
        private IWebElement emailInput;

        [FindsBy(How = How.Id, Using = "login_password")]
        private IWebElement passwordInput; 

        [FindsBy(How = How.XPath, Using = "//form[@id=\"login\"]/div[4]//button")]
        private IWebElement signInBtn;

        //register
        [FindsBy(How = How.XPath, Using = "//a[@href='/register']")]
        private IWebElement registerLink;

        public LoginPage(IWebDriver driver) : base(driver) { }

        public HomePage Login(LoginData loginData)
        {           
            EnterText(emailInput, loginData.Email);
            EnterText(passwordInput, loginData.Password);
            Thread.Sleep(2000);
            ClickElement(signInBtn);
            Thread.Sleep(2000);
            return new HomePage(driver);
        }

        public RegisterPage GoToRegisterPage()
        {
            ClickElement(registerLink);
            Thread.Sleep(2000);
            return new RegisterPage(driver);
        }
        
    }
}
