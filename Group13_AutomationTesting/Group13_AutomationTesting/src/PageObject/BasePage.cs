using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.PageObject
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait webDriverWait;

        public IWebDriver Driver { get { return driver; } }

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            this.webDriverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            PageFactory.InitElements(driver, this);
        }

        protected void ClickElement(IWebElement element)
        {
            webDriverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(element));
            element.Click();
        }

        protected void EnterText(IWebElement element, string text)
        {
            webDriverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(element));
            element.Click();
            element.SendKeys(OpenQA.Selenium.Keys.Control + "a");
            element.SendKeys(OpenQA.Selenium.Keys.Delete);
            element.SendKeys(text);
        }

        public string CaptureScreenshot(string fileNamePrefix = "screenshot", string folderName = "Screenshots")
        {
            EnsureDirectory(folderName);
            var safePrefix = SanitizeFileName(fileNamePrefix);
            var filePath = Path.GetFullPath(Path.Combine(folderName, $"{safePrefix}.png"));
            var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
            screenshot.SaveAsFile(filePath);
            return filePath;
        }

        //Helpers
        private static void EnsureDirectory(string folderName)
        {
            var path = Path.GetFullPath(folderName);
            if(!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private static string SanitizeFileName(string fileName)
        {
            foreach(var c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');           
            }
            return string.IsNullOrWhiteSpace(fileName) ? "file" : fileName.Trim();
        }

        protected void ScrollToElement(IWebElement element, int deltaY = 500)
        {
            WheelInputDevice.ScrollOrigin scrollOrigin = new WheelInputDevice.ScrollOrigin
            {
                Element = element
            };
            new Actions(driver).ScrollFromOrigin(scrollOrigin, 0, deltaY).Perform();
        }
    }
}
