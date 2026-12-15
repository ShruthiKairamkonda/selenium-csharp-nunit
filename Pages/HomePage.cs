using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
namespace SeleniumCSharpNUnit.Pages;
public class HomePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private readonly By _heading = By.TagName("h1");
    public HomePage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }
    public void Open(string url) => _driver.Navigate().GoToUrl(url);
    public bool HeadingVisible() => _wait.Until(d => d.FindElement(_heading).Displayed);
}
