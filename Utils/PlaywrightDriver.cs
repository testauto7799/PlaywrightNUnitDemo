using Microsoft.Playwright;
using System;

namespace PlaywrightNUnitDemo.Utils
{
    internal class PlaywrightDriver:IDisposable
    {
        private readonly Task<IPage> _page;
      
        public PlaywrightDriver() => _page = InitializePlaywright();

        public IPage Page => _page.Result;

        protected IBrowser? _browser;

        private async Task<IPage> InitializePlaywright()
        {

            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await _browser.NewContextAsync();
            return await context.NewPageAsync();
        }

        public void Dispose() => _browser?.CloseAsync();
    }
}
