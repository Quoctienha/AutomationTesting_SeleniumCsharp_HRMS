using Group13_AutomationTesting.src.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.Test
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected string url = "https://sote-next-gen-hrm-front-end.vercel.app/";
        protected string browser;

        public BaseTest(string browserName)
        {
            this.browser = browserName;
        }

        [SetUp]
        public void Setup()
        {
            driver = BrowserFactory.InitBrowser(this.browser);
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(url);
            
        }

        [TearDown] 
        public void Teardown()
        {
            BrowserFactory.CloseAllDriver();
        }
    }
}
