using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.PageObject
{
    public class HomePage : BasePage
    {
        [FindsBy(How = How.XPath, Using = "//header/div[@class='header-user-section']/button")]
        private IWebElement GoToLoginBtn;

        public HomePage(IWebDriver driver) : base(driver) { }

        public void GoToLoginPage()
        {
            ClickElement(GoToLoginBtn);
        }
        
    }
}
