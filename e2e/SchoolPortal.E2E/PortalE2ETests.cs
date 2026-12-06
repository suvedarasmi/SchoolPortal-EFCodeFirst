using System.Net;
using System.Net.Http.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SchoolPortal.E2E;

/// <summary>
/// End-to-end browser tests: Selenium drives the real React app,
/// which calls the real API and database.
///
/// Start SQL Server, the API and the React app first (see README),
/// then run these as the final validation layer.
///
/// Environment variables:
/// E2E_BASE_URL - React app (default http://localhost:5173)
/// E2E_API_URL - API (default http://localhost:5080)
/// E2E_HEADLESS=false - show the browser
/// </summary>
public class PortalE2ETests : IDisposable
{
    private const string Password = "Password123!";
    private const string TokenKey = "schoolPortalToken";

    private static readonly HttpClient Http = new(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

    private readonly IWebDriver driver;

    private readonly string baseUrl =
        (Environment.GetEnvironmentVariable("E2E_BASE_URL")
         ?? "http://localhost:5173").TrimEnd('/');

    private readonly string apiUrl =
        (Environment.GetEnvironmentVariable("E2E_API_URL")
         ?? "http://localhost:5080").TrimEnd('/');

    public PortalE2ETests()
    {
        var options = new ChromeOptions();

        if (!string.Equals(
                Environment.GetEnvironmentVariable("E2E_HEADLESS"),
                "false",
                StringComparison.OrdinalIgnoreCase))
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--ignore-certificate-errors");
        options.AddArgument("--allow-insecure-localhost");

        driver = new ChromeDriver(options);
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }

    private WebDriverWait Wait(int seconds = 20)
    {
        return new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
    }

    private void WaitForDashboard()
    {
        Wait().Until(d =>
            d.PageSource.Contains("Good day", StringComparison.OrdinalIgnoreCase));
    }

    private void WaitForSignIn()
    {
        Wait().Until(d =>
            d.PageSource.Contains("Sign in", StringComparison.OrdinalIgnoreCase));
    }

    private void SetDateOfBirth(string date)
    {
        var dateInput = driver.FindElement(By.Name("dateOfBirth"));

        ((IJavaScriptExecutor)driver).ExecuteScript(
            """
            const input = arguments[0];
            const value = arguments[1];
            const setter = Object.getOwnPropertyDescriptor(
                window.HTMLInputElement.prototype, 'value'
            ).set;

            setter.call(input, value);
            input.dispatchEvent(new Event('input', { bubbles: true }));
            input.dispatchEvent(new Event('change', { bubbles: true }));
            """,
            dateInput,
            date);
    }

    private string Register(string designation)
    {
        var email =
            $"{designation.ToLowerInvariant()}.{Guid.NewGuid().ToString("N")[..10]}@example.test";

        driver.Navigate().GoToUrl(baseUrl + "/register");

        Wait().Until(d =>
            d.FindElements(By.Name("name")).Count > 0);

        driver.FindElement(By.Name("name"))
            .SendKeys("E2E " + designation);

        SetDateOfBirth("1990-01-01");

        new SelectElement(
            driver.FindElement(By.Name("designation")))
            .SelectByText(designation);

        driver.FindElement(By.Name("email"))
            .SendKeys(email);

        driver.FindElement(By.Name("password"))
            .SendKeys(Password);

        driver.FindElement(
            By.CssSelector("form button[type='submit'], form button:not([type])"))
            .Click();

        WaitForDashboard();

        return email;
    }

    private async Task<string> RegisterThroughApiAsync(string designation)
    {
        var email =
            $"{designation.ToLowerInvariant()}.{Guid.NewGuid().ToString("N")[..10]}@example.test";

        var response = await Http.PostAsJsonAsync(
            $"{apiUrl}/api/Auth/register",
            new
            {
                name = "E2E " + designation,
                dateOfBirth = "1990-01-01",
                designation,
                email,
                password = Password
            });

        response.EnsureSuccessStatusCode();

        return email;
    }

    private void Login(string email, string password = Password)
    {
        driver.Navigate().GoToUrl(baseUrl + "/login");

        Wait().Until(d =>
            d.FindElements(By.Name("email")).Count > 0);

        driver.FindElement(By.Name("email"))
            .SendKeys(email);

        driver.FindElement(By.Name("password"))
            .SendKeys(password);

        driver.FindElement(
            By.CssSelector("form button[type='submit'], form button:not([type])"))
            .Click();
    }

    private string? StoredToken()
    {
        return ((IJavaScriptExecutor)driver).ExecuteScript(
            $"return window.localStorage.getItem('{TokenKey}');") as string;
    }

    private IWebElement WaitForRow(string name)
    {
        var rowLocator = By.XPath($"//tr[contains(.,'{name}')]");

        return Wait().Until(d =>
        {
            var rows = d.FindElements(rowLocator);
            return rows.Count > 0 ? rows[0] : null;
        })!;
    }

    [Fact]
    public void UserCanRegisterAsStudentAndAsTeacher()
    {
        Register("Student");

        Assert.Contains("Student access", driver.PageSource);

        driver.FindElement(
            By.XPath("//button[contains(.,'Sign out')]"))
            .Click();

        WaitForSignIn();

        Register("Teacher");

        Assert.Contains("Teacher access", driver.PageSource);
        Assert.Contains("Student records", driver.PageSource);
    }

    [Fact]
    public async Task LoginStoresAJwtSession_ThatSurvivesRefresh_AndIsValidatedByTheApi()
    {
        var email = await RegisterThroughApiAsync("Student");

        Login(email);
        WaitForDashboard();

        var token = StoredToken();

        Assert.NotNull(token);
        Assert.Equal(3, token!.Split('.').Length);

        driver.Navigate().Refresh();
        WaitForDashboard();

        using var withToken = new HttpRequestMessage(
            HttpMethod.Get,
            $"{apiUrl}/api/Records");

        withToken.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        Assert.Equal(
            HttpStatusCode.OK,
            (await Http.SendAsync(withToken)).StatusCode);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await Http.GetAsync($"{apiUrl}/api/Records")).StatusCode);

        using var studentWrite = new HttpRequestMessage(
            HttpMethod.Post,
            $"{apiUrl}/api/Records")
        {
            Content = JsonContent.Create(new
            {
                studentName = "Hacker",
                email = "hacker@example.test",
                course = "None",
                grade = 10
            })
        };

        studentWrite.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", token);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            (await Http.SendAsync(studentWrite)).StatusCode);
    }

    [Fact]
    public async Task LoginWithAWrongPasswordShowsAnErrorAndDoesNotSignIn()
    {
        var email = await RegisterThroughApiAsync("Student");

        Login(email, "WrongPassword1!");

        var alert = Wait().Until(d =>
        {
            var found = d.FindElements(By.CssSelector("[role='alert']"));
            return found.Count > 0 ? found[0] : null;
        })!;

        Assert.Contains("Invalid email or password", alert.Text);
        Assert.DoesNotContain("Good day", driver.PageSource);
        Assert.Null(StoredToken());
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
            By.XPath("//button[contains(.,'Add record')]"))
            .Click();

        var row = WaitForRow(name);

        Assert.Contains("Physics", row.Text);

        row.FindElement(
            By.XPath(".//button[contains(.,'Edit')]"))
            .Click();

        var nameBox = driver.FindElement(By.Name("studentName"));

        nameBox.Clear();
        nameBox.SendKeys(name + " Updated");

        driver.FindElement(
            By.XPath("//button[contains(.,'Update record')]"))
            .Click();

        row = WaitForRow(name + " Updated");

        row.FindElement(
            By.XPath(".//button[contains(.,'Delete')]"))
            .Click();

        driver.SwitchTo().Alert().Accept();

        var deletedRow =
            By.XPath($"//tr[contains(.,'{name} Updated')]");

        Wait().Until(d =>
            d.FindElements(deletedRow).Count == 0);
    }

    [Fact]
    public void StudentHasReadOnlyAccess()
    {
        Register("Student");

        Assert.Contains("read-only access", driver.PageSource);

        Assert.Empty(driver.FindElements(
            By.XPath("//button[contains(.,'Add record')]")));

        Assert.Empty(driver.FindElements(
            By.XPath("//button[contains(.,'Edit')]")));

        Assert.Empty(driver.FindElements(
            By.XPath("//button[contains(.,'Delete')]")));

        Assert.DoesNotContain("Add student record", driver.PageSource);
    }

    [Fact]
    public void UserCanLogout()
    {
        Register("Student");

        Assert.NotNull(StoredToken());

        driver.FindElement(
            By.XPath("//button[contains(.,'Sign out')]"))
            .Click();

        WaitForSignIn();

        Assert.Contains("Sign in", driver.PageSource);
        Assert.Null(StoredToken());

        driver.Navigate().GoToUrl(baseUrl + "/");

        WaitForSignIn();

        Assert.DoesNotContain("Good day", driver.PageSource);
    }
}