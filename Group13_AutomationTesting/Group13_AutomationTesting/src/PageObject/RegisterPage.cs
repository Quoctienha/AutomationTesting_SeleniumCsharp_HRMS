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
    public class RegisterPage : BasePage
    {
        [FindsBy(How = How.Id, Using = "register_fullName")]
        private IWebElement fullNameInput;

        [FindsBy(How = How.Id, Using = "register_email")]
        private IWebElement emailInput;

        [FindsBy(How = How.Id, Using = "register_password")]
        private IWebElement passwordInput;

        [FindsBy(How = How.Id, Using = "register_confirmPassword")]
        private IWebElement confirmPasswordInput;

        [FindsBy(How = How.Id, Using = "register_phone")]
        private IWebElement phoneInput;

        [FindsBy(How = How.Id, Using = "register_citizenId")]
        private IWebElement citizenIdInput;

        [FindsBy(How = How.XPath, Using = "//div[@class='ant-select-selector']")]
        private IWebElement genderInput;

        [FindsBy(How = How.XPath, Using = "//div[@class='rc-virtual-list']/div/div/div/div")]
        private IList<IWebElement> genderOptions;

        [FindsBy(How = How.XPath, Using = "//div[@class='ant-picker-input']/input")]
        private IWebElement dateOfBirthInput;

        [FindsBy(How = How.Id, Using = "register_address")]
        private IWebElement addressInput;

        [FindsBy(How = How.XPath, Using = "//button[@type='submit']")]
        private IWebElement registerBtn;

        //Toasts
        //Alert
        [FindsBy(How = How.XPath, Using = "//div[@role='alert']")]
        private IWebElement alertToast;



        public RegisterPage(IWebDriver driver) : base(driver) { }

        public LoginPage Register(RegisterData registerData)
        {
            EnterText(fullNameInput, registerData.Fullname);
            Thread.Sleep(1000);
            EnterText(emailInput, registerData.Email);
            Thread.Sleep(1000);
            EnterText(passwordInput, registerData.Password);
            Thread.Sleep(1000);
            EnterText(confirmPasswordInput, registerData.ConfirmPassword);
            Thread.Sleep(1000);
            EnterText(phoneInput, registerData.Phone);
            Thread.Sleep(1000);
            EnterText(citizenIdInput, registerData.CitizenID);
            Thread.Sleep(1000);
            EnterText(dateOfBirthInput, registerData.DoB);
            Thread.Sleep(1000);
            InputGender(registerData.gender);
            EnterText(addressInput, registerData.Address);
            Thread.Sleep(1000);

            ScrollToElement(registerBtn);
            ClickElement(registerBtn);
            Thread.Sleep(1000);

            return new LoginPage(driver);
        }

        private void InputGender(string gender)
        {
            int num = 0;
            if(gender.ToLower() == "female")
            {
                num = 1;
            }
            else if(gender.ToLower() != "male")
            {
                num = 2;
            }
            ClickElement(genderInput);
            Thread.Sleep(1000);
            ClickElement(genderOptions[num]);
        }

        public bool IsAlertEqualTo(string message)
        {
            return alertToast.Text.Equals(message);
        }
        
    }
}
