
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SchoolPortal.E2E;

public class PortalE2ETests : IDisposable
{
    private readonly IWebDriver driver;

    private readonly string baseUrl =
        Environment.GetEnvironmentVariable("E2E_BASE_URL")
        ?? "http://localhost:5173";

    public PortalE2ETests()
    {
        var options = new ChromeOptions();

        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--ignore-certificate-errors");
        options.AddArgument("--allow-insecure-localhost");

        driver = new ChromeDriver(options);
    }

    private void Register(string role)
    {
        var suffix = Guid.NewGuid().ToString("N")[..10];

        driver.Navigate().GoToUrl(baseUrl + "/register");

        driver.FindElement(By.Name("name"))
            .SendKeys("E2E " + role);

        driver.FindElement(By.Name("dateOfBirth"))
            .SendKeys("01011990");

        driver.FindElement(By.Name("designation"))
            .SendKeys(role);

        new SelectElement(
            driver.FindElement(By.Name("role"))
        ).SelectByText(role);

        driver.FindElement(By.Name("email"))
            .SendKeys($"{role.ToLowerInvariant()}.{suffix}@example.test");

        driver.FindElement(By.Name("password"))
            .SendKeys("Password123!");

        driver.FindElement(
            By.CssSelector("form button[type='submit'], form button:not([type])")
        ).Click();

        new WebDriverWait(driver, TimeSpan.FromSeconds(15))
            .Until(d => d.PageSource.Contains("Good day"));
    }

    private IWebElement WaitForRow(string name)
    {
        var rowLocator = By.XPath(
            $"//tr[contains(.,'{name}')]"
        );

        return new WebDriverWait(driver, TimeSpan.FromSeconds(15))
            .Until(d =>
            {
                var rows = d.FindElements(rowLocator);
                return rows.Count > 0 ? rows[0] : null;
            })!;
    }

    [Fact]
    public void UserCanRegisterAndReachDashboard()
    {
        Register("Student");

        Assert.Contains("Student records", driver.PageSource);
    }

    [Fact]
    public void TeacherCanCreateUpdateAndDeleteRecord()
    {
        Register("Teacher");

        var suffix = Guid.NewGuid().ToString("N")[..6];
        var name = "Browser Student " + suffix;

        driver.FindElement(By.Name("studentName"))
            .SendKeys(name);

        driver.FindElement(By.Name("email"))
            .SendKeys(suffix + "@example.test");

        driver.FindElement(By.Name("course"))
            .SendKeys("Physics");

        driver.FindElement(By.Name("grade"))
            .SendKeys("85");

        driver.FindElement(
            By.XPath("//button[contains(.,'Add record')]")
        ).Click();

        // Wait until the actual table row appears.
        var row = WaitForRow(name);

        row.FindElement(
            By.XPath(".//button[contains(.,'Edit')]")
        ).Click();

        var nameBox = driver.FindElement(
            By.Name("studentName")
        );

        nameBox.Clear();
        nameBox.SendKeys(name + " Updated");

        driver.FindElement(
            By.XPath("//button[contains(.,'Update record')]")
        ).Click();

        // Wait for the updated table row.
        row = WaitForRow(name + " Updated");

        row.FindElement(
            By.XPath(".//button[contains(.,'Delete')]")
        ).Click();

        driver.SwitchTo().Alert().Accept();

        // Wait until the deleted row disappears.
        var updatedRowLocator = By.XPath(
            $"//tr[contains(.,'{name} Updated')]"
        );

        new WebDriverWait(driver, TimeSpan.FromSeconds(15))
            .Until(d => d.FindElements(updatedRowLocator).Count == 0);
    }

    [Fact]
    public void StudentHasReadOnlyAccess()
    {
        Register("Student");

        Assert.Contains("read-only access", driver.PageSource);
        Assert.DoesNotContain("Add student record", driver.PageSource);
        Assert.DoesNotContain("Delete", driver.PageSource);
    }

    [Fact]
    public void UserCanLogout()
    {
        Register("Student");

        driver.FindElement(
            By.XPath("//button[contains(.,'Sign out')]")
        ).Click();

        new WebDriverWait(driver, TimeSpan.FromSeconds(10))
            .Until(d => d.PageSource.Contains("Sign in"));

        Assert.Contains("Sign in", driver.PageSource);
    }

    public void Dispose()
    {
        driver.Quit();
    }
}
