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

        private PlaywrightDriver playwrightDriver;
        protected IPage page;
        private LoginPage loginPage;
        private HomePage homePage;
        private EmployeesPage employeesPage;

        [SetUp]
        public async Task Setup() 
        {
            playwrightDriver = new PlaywrightDriver();
            page = playwrightDriver.Page;
            await page.GotoAsync(appUrl);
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
            playwrightDriver.Dispose();
        }   
    }
}
