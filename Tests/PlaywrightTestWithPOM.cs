using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using PlaywrightNUnitDemo.Pages;
using PlaywrightNUnitDemo.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightNUnitDemo.Tests
{
    public class PlaywrightTestWithPOM
    {
        const string appUrl = "https://eaapp.somee.com/";
        const string username = "admin";
        const string password = "password";
        string employeeName = "John Doe";

        public IPage page;

        LoginPage loginPage;
        HomePage homePage;
        EmployeesPage employeesPage;

        [SetUp]
        public async Task Setup() 
        { 
            var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,

            });
            var context = await browser.NewContextAsync();
            page = await context.NewPageAsync();
            await page.GotoAsync(appUrl);
            await page.WaitForTimeoutAsync(2000);
            loginPage = new LoginPage(page);
            homePage = new HomePage(page);
            employeesPage = new EmployeesPage(page);
        }

        [Test]
        public async Task EaAppLogin_CreateEmployee_Test_001()
        {
            await loginPage.ClickLoginAsync();
            await loginPage.Login(username, password);
            await homePage.IsEmployeesLinkVisibleAsync();
            await homePage.ClickEmployeesLinkAsync();
            await employeesPage.ClickCreateEmployeeLinkAsync();
            await employeesPage.CreateEmployeeAsync(employeeName);
            
        }

        [TearDown]
        public async Task TearDown()
        {         
            await page.CloseAsync();
            await page.Context.CloseAsync();
        }   
    }
}
