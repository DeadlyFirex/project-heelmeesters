using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace project_heelmeesters.Tests.Integration.Base;

public class BaseTest : IDisposable
{
    public BaseTest()
    {
        new DriverManager().SetUpDriver(new ChromeConfig());
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        Driver = new ChromeDriver(options);
    }

    protected IWebDriver Driver { get; }

    public void Dispose()
    {
        Driver.Quit();
    }
}