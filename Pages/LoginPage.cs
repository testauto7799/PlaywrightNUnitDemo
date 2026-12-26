using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlaywrightNUnitDemo.Pages
{
    public class LoginPage
    {
        private IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        private ILocator loginLink => _page.GetByRole(AriaRole.Link, new() { Name = "Login" });
        private ILocator usernameField =>_page.GetByLabel("User Name");
        private ILocator passwordField => _page.GetByLabel("Password");
        private ILocator rememberMeCheckbox => _page.Locator("#RememberMe");

        //private ILocator signInBtn => _page.Locator("//button[text()='Sign In']");
        private ILocator signInBtn => _page.Locator("text='Sign In'");

        public async Task ClickLoginAsync() => await loginLink.ClickAsync();

        public async Task Login(string username, string password)
        {
            await EnterUsernameAsync(username);
            await EnterPasswordAsync(password);
            await CheckRememberMeAsync();
            await ClickSignInAsync();
        }

        public async Task EnterUsernameAsync(string username) => await usernameField.FillAsync(username);

        public async Task EnterPasswordAsync(string password) => await passwordField.FillAsync(password);

        public async Task CheckRememberMeAsync() => await rememberMeCheckbox.CheckAsync();

        public async Task ClickSignInAsync() => await signInBtn.ClickAsync();
    }
}
