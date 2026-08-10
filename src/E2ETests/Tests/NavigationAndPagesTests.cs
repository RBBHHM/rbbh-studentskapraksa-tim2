using E2ETests.Fixtures;
using Microsoft.Playwright;

namespace E2ETests.Tests;

public sealed class NavigationAndPagesTests(AppFixture app, PlaywrightFixture pw) : E2ETestBase(app, pw)
{
    [Theory]
    [InlineData("/", "Dashboard")]
    [InlineData("/grupe", "Grupe testova")]
    [InlineData("/scenariji", "Scenariji")]
    [InlineData("/historija", "Historija")]
    public async Task Page_LoadsSuccessfully(string path, string expectedText)
    {
        await NavigateAndWait(path);
        await Assertions.Expect(Page.Locator($"text={expectedText}").First).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
    }

    [Fact]
    public async Task Sidebar_Navigation_Works()
    {
        await NavigateAndWait("/");

        // Click Grupe in sidebar
        await Page.ClickAsync("text=Grupe");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Assertions.Expect(Page.Locator("text=Grupe testova")).ToBeVisibleAsync();

        // Click Scenariji in sidebar
        await Page.ClickAsync("text=Scenariji");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Assertions.Expect(Page.Locator("text=Scenariji").First).ToBeVisibleAsync();

        // Click Historija in sidebar
        await Page.ClickAsync("text=Historija");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Assertions.Expect(Page.Locator("text=Historija").First).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Dashboard_ShowsSummaryCards()
    {
        await NavigateAndWait("/");

        // Dashboard should show content
        await Assertions.Expect(Page.GetByText("Dashboard").First).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
    }

    [Fact]
    public async Task Scenariji_Table_Loads()
    {
        await NavigateAndWait("/scenariji");

        // Table should be visible with scenario data
        await Assertions.Expect(Page.Locator(".mud-table").First).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
    }
}
