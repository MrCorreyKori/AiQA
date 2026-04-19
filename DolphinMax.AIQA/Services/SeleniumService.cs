using DolphinMax.AIQA.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace DolphinMax.AIQA.Services
{
    public class SeleniumService : IDisposable
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public SeleniumService()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            // Uncomment for faster runs
            // options.AddArgument("--headless=new");

            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        // ==================================================
        // LOGIN TEST RUNNER
        // ==================================================
        public TestResult RunLoginTest(LoginTestCase test)
        {
            TestResult result = new TestResult();
            result.Description = test.Description;

            try
            {
                bool actual = LoginOrangeHRM(
                    test.Username,
                    test.Password
                );

                if (actual == test.ShouldSucceed)
                {
                    result.Status = "PASS";
                    result.Message = "Expected behavior matched.";
                }
                else
                {
                    result.Status = "FAIL";
                    result.Message =
                        "Expected: " + test.ShouldSucceed +
                        " | Actual: " + actual;
                }
            }
            catch (Exception ex)
            {
                result.Status = "ERROR";
                result.Message = ex.Message;
            }

            return result;
        }

        // ==================================================
        // LOGIN
        // ==================================================
        public bool LoginOrangeHRM(string username, string password)
        {
            try
            {
                driver.Navigate().GoToUrl(
                    "https://opensource-demo.orangehrmlive.com/"
                );

                IWebElement txtUser =
                    WaitForVisible(By.Name("username"));

                txtUser.Clear();
                txtUser.SendKeys(username);

                IWebElement txtPass =
                    WaitForVisible(By.Name("password"));

                txtPass.Clear();
                txtPass.SendKeys(password);

                WaitForVisible(
                    By.CssSelector("button[type='submit']")
                ).Click();

                wait.Until(d =>
                    d.Url.ToLower().Contains("dashboard") ||
                    d.PageSource.Contains("Invalid credentials") ||
                    d.PageSource.Contains("Required")
                );

                return driver.Url.ToLower().Contains("dashboard");
            }
            catch
            {
                return false;
            }
        }

        // ==================================================
        // SESSION CHECK
        // ==================================================
        public bool IsLoggedIn()
        {
            try
            {
                return driver.Url.ToLower().Contains("dashboard")
                    || driver.PageSource.Contains("Dashboard");
            }
            catch
            {
                return false;
            }
        }

        // ==================================================
        // MENU NAVIGATION
        // ==================================================
        public bool OpenMenu(string menuText)
        {
            try
            {
                WaitForVisible(
                    By.XPath("//span[text()='" + menuText + "']")
                ).Click();

                System.Threading.Thread.Sleep(1200);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public TestResult RunMenuSmokeTest(string menuName)
        {
            TestResult result = new TestResult();
            result.Description = "Open " + menuName + " Module";

            try
            {
                bool opened = OpenMenu(menuName);

                if (opened)
                {
                    result.Status = "PASS";
                    result.Message =
                        menuName + " opened successfully.";
                }
                else
                {
                    result.Status = "FAIL";
                    result.Message =
                        "Could not open " + menuName;
                }
            }
            catch (Exception ex)
            {
                result.Status = "ERROR";
                result.Message = ex.Message;
            }

            return result;
        }

        // ==================================================
        // LEAVE PAGE
        // ==================================================
        public bool OpenLeavePage()
        {
            try
            {
                OpenMenu("Leave");

                wait.Until(d =>
                    d.Url.ToLower().Contains("leave")
                );

                return true;
            }
            catch
            {
                return false;
            }
        }

        public TestResult RunLeavePageSmokeTest()
        {
            TestResult result = new TestResult();
            result.Description = "Open Leave Module";

            try
            {
                bool opened = OpenLeavePage();

                if (opened)
                {
                    result.Status = "PASS";
                    result.Message =
                        "Leave page opened successfully.";
                }
                else
                {
                    result.Status = "FAIL";
                    result.Message =
                        "Could not open Leave page.";
                }
            }
            catch (Exception ex)
            {
                result.Status = "ERROR";
                result.Message = ex.Message;
            }

            return result;
        }

        // ==================================================
        // APPLY LEAVE PAGE
        // ==================================================
        public TestResult RunApplyLeaveSmokeTest()
        {
            TestResult result = new TestResult();
            result.Description = "Open Apply Leave Page";

            try
            {
                OpenLeavePage();

                bool clicked = TryClickAny(
                    By.XPath("//a[contains(.,'Apply')]"),
                    By.XPath("//a[contains(@href,'apply')]"),
                    By.XPath("//span[contains(.,'Apply')]")
                );

                if (!clicked)
                {
                    result.Status = "FAIL";
                    result.Message =
                        "Apply Leave link not found.";
                    return result;
                }

                System.Threading.Thread.Sleep(1500);

                result.Status = "PASS";
                result.Message =
                    "Apply Leave page opened.";
            }
            catch (Exception ex)
            {
                result.Status = "FAIL";
                result.Message = ex.Message;
            }

            return result;
        }

        // ==================================================
        // GENERIC CLICK FALLBACK
        // ==================================================
        private bool TryClickAny(params By[] selectors)
        {
            foreach (By by in selectors)
            {
                try
                {
                    WaitForVisible(by).Click();
                    return true;
                }
                catch
                {
                    // continue hunting
                }
            }

            return false;
        }

        // ==================================================
        // COMMON WAIT
        // ==================================================
        private IWebElement WaitForVisible(By by)
        {
            return wait.Until(d =>
            {
                try
                {
                    IWebElement el = d.FindElement(by);

                    if (el.Displayed && el.Enabled)
                        return el;

                    return null;
                }
                catch
                {
                    return null;
                }
            });
        }

        // ==================================================
        // CLOSE
        // ==================================================
        public void Close()
        {
            try
            {
                driver.Quit();
            }
            catch
            {
                // software remains dramatic
            }
        }

        public void Dispose()
        {
            Close();
        }
    }
}