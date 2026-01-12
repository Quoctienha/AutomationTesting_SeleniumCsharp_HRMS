using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.Utils
{
    public class BrowserFactory
    {
        private static readonly IDictionary<string, IWebDriver> Drivers = new Dictionary<string, IWebDriver>();
        
        public static IWebDriver InitBrowser(string browserName)
        {
            IWebDriver driver;
            // Lấy đường dẫn thư mục Drivers tương đối với project
            //string driverPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drivers");
            //Console.WriteLine(driverPath);

            switch (browserName)
            {
                case "Edge":
                    driver = new EdgeDriver(@"src\Drivers\edgedriver_win64\msedgedriver.exe");
                    Drivers.Add("Edge", driver);
                    break;
                
                case "Chrome":
                default:            
                    driver = new ChromeDriver(@"src\Drivers\chromedriver-win64\chromedriver.exe");
                    Drivers.Add("Chrome", driver);
                    break;

            }

            return driver;
        }

        public static void CloseAllDriver()
        {
            foreach(var key in Drivers.Keys)
            {
                Drivers[key].Quit();
                Drivers[key].Dispose();
            }
            Drivers.Clear();
        }
    }
}

