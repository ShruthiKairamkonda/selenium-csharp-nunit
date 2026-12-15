using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumCSharpNUnit.Pages;
namespace SeleniumCSharpNUnit.Tests;
[TestFixture, Parallelizable]
public class HomeTests
{
    private IWebDriver _driver = null!;
    [SetUp] public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        _driver = new ChromeDriver(options);
    }
    [Test, Category("Smoke")]
    public void HomePageLoads()
    {
        var home = new HomePage(_driver);
        home.Open("https://www.selenium.dev/");
        Assert.That(home.HeadingVisible(), Is.True);
    }
    [TearDown] public void TearDown() => _driver.Quit();
}
