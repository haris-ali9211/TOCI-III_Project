using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TOCI_III_Project
{
    public class BaseClass
    {
        public static IWebDriver driver;
        public static WebDriverWait wait;
        string EntryPoint_Url = "https://www.saucedemo.com/";
        public IWebDriver SeleniumInit()
        {
            IWebDriver chromeDriver = new ChromeDriver();
            driver = chromeDriver;
            driver.Manage().Window.Maximize();
            driver.Url = EntryPoint_Url;
            return driver;
        }

        public void CloseIt()
        {
            driver.Close();
        }


        internal void Selenium_driver()
        {
            throw new NotImplementedException();
        }

        public IWebElement WaitForElement(By by)
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(by));
        }
    }
}
