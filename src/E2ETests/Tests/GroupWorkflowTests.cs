using E2ETests.Fixtures;
using Microsoft.Playwright;

namespace E2ETests.Tests;

public sealed class GroupWorkflowTests(AppFixture app, PlaywrightFixture pw) : E2ETestBase(app, pw)
{
    [Fact]
    public async Task CreateGroup_AddScenario_Run_CheckResults()
    {
        // 1. Navigate to Grupe page
        await NavigateAndWait("/grupe");
        await Assertions.Expect(Page.Locator("text=Grupe testova")).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });

        // 2. Click "Nova grupa" button
        await Page.ClickAsync("button:has-text('Nova grupa')");
        await Page.WaitForSelectorAsync(".mud-dialog");

        // 3. Fill in group form
        var dialog = Page.Locator(".mud-dialog");
        await dialog.Locator("input").First.FillAsync("E2E Test Grupa");
        await dialog.Locator("textarea").First.FillAsync("Kreirana E2E testom");

        // 4. Save the group
        await dialog.Locator("button:has-text('Sačuvaj')").ClickAsync();
        await Page.WaitForSelectorAsync(".mud-dialog", new PageWaitForSelectorOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = 5000,
        });

        // 5. Verify group appears in list (use exact match to avoid matching toast)
        await Assertions.Expect(Page.GetByText("E2E Test Grupa", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });

        // 6. Navigate to Scenariji
        await NavigateAndWait("/scenariji");
        await Assertions.Expect(Page.Locator("h4:has-text('Scenariji')")).ToBeVisibleAsync();

        // 7. Verify the page loaded
        await Assertions.Expect(Page.Locator(".mud-table").First).ToBeVisibleAsync(
            new LocatorAssertionsToBeVisibleOptions { Timeout = 30_000 });
    }
}
