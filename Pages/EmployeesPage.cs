using Microsoft.Playwright;
using PlaywrightNUnitDemo.Utils;
using System;

namespace PlaywrightNUnitDemo.Pages
{
    internal class EmployeesPage
    {
        private IPage _page;

        public EmployeesPage(IPage page)
        {
            _page = page;
        }

        private ILocator createEmployeeLink => _page.Locator("//a[@href='/Employee/Create']");
        private ILocator fullNameField => _page.GetByLabel("Full Name");
        private ILocator ageField => _page.Locator("#Age");
        private ILocator monthlySalaryField => _page.GetByLabel("Monthly Salary");
        private ILocator durationWorkedField => _page.Locator("#DurationWorked");
        private ILocator gradeDropdown => _page.Locator("#Grade");
        private ILocator emailAddressField => _page.GetByLabel("Email Address");
        private ILocator submitButton => _page.Locator(".btn-submit:nth-of-type(1)");


        public async Task ClickCreateEmployeeLinkAsync() => await createEmployeeLink.ClickAsync();

        internal async Task CreateEmployeeAsync(string employeeName)
        {
            string employeeFullName = employeeName + RandomNumberUtil.GenerateRandomNumber(00001, 99999).ToString();
            await fullNameField.FillAsync(employeeFullName);
            await ageField.FillAsync("33");
            await monthlySalaryField.FillAsync("50000");
            await durationWorkedField.FillAsync("36");
            await gradeDropdown.SelectOptionAsync(new SelectOptionValue { Label = "Middle" });
            await emailAddressField.FillAsync($"{employeeFullName.Replace(" ", ".")}@example.com");
            await submitButton.ClickAsync();
        }
    }
}

