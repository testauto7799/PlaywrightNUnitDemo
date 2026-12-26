using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace PlaywrightNUnitDemo.Tests
{
    public class PlaywrightNunitTests1 : PageTest
    {
        const string appUrl = "https://eaapp.somee.com/";
        const string username = "admin";
        const string password = "password";

        [SetUp]
        public async Task Setup()
        {
            await Page.GotoAsync(appUrl);
            await Page.WaitForTimeoutAsync(2000);
        }

        [Test]
        public async Task EaAppLogin_CreateEmployee_Test_001()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            //await Expect(Page).ToHaveURLAsync(appUrl + "Account/Login");
            await Page.GetByLabel("User Name").FillAsync(username);
            await Page.GetByLabel("Password").FillAsync(password);
            await Page.Locator("#RememberMe").CheckAsync();
            await Page.Locator("//button[text()='Sign In']").ClickAsync();
          //  await Page.WaitForTimeoutAsync(2000);
            var employeesLink = Page.Locator("//a[@class='nav-link' and contains(text(),'Employees')]");
            await Expect(employeesLink).ToBeVisibleAsync();
            await employeesLink.ClickAsync();
            await Page.Locator("//a[@href='/Employee/Create']").ClickAsync();
            await Page.GetByLabel("Full Name").FillAsync("John Doe1");
            await Page.Locator("#Age").FillAsync("33");
            await Page.GetByLabel("Monthly Salary").FillAsync("50000");
            await Page.Locator("#DurationWorked").FillAsync("36");
            var gradeDropdown = Page.Locator("#Grade");
            await gradeDropdown.SelectOptionAsync(new SelectOptionValue { Label = "Middle" });
            await Page.GetByLabel("Email Address").FillAsync("john.doe1@example.com");
            await Page.Locator(".btn-submit:nth-of-type(1)").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);
        }
    }
}
