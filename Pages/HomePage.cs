using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlaywrightNUnitDemo.Pages
{
    internal class HomePage
    {
        private IPage _page;    

        public HomePage(IPage page)
        {
            _page = page;
        }

        private ILocator employeesLink => _page.Locator("//a[@class='nav-link' and contains(text(),'Employees')]");

        public async Task<bool> IsEmployeesLinkVisibleAsync() => await employeesLink.IsVisibleAsync();

        public async Task ClickEmployeesLinkAsync() => await employeesLink.ClickAsync();




    }
}
