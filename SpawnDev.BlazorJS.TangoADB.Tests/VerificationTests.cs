using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace SpawnDev.BlazorJS.TangoADB.Tests;

/// <summary>
/// Drives the demo's Wrapper Verification page in a real Chromium browser. This exercises the
/// production bundle load (<c>Tango.Init</c> -> dynamic import of tango-adb.js) and confirms that
/// every wrapped C# class maps to a resolvable export on the <c>TangoADB</c> global. No device is
/// required - this is the honestly-automatable slice of the library's behaviour.
/// </summary>
[TestFixture]
public class VerificationTests : PageTest
{
    [Test]
    public async Task AllWrapperExportsResolve()
    {
        await Page.GotoAsync($"{DemoServerFixture.BaseUrl}/verification", new()
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = 60_000,
        });

        // ClickAsync auto-waits for the button to be actionable, which also covers Blazor WASM boot.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Run checks" })
            .ClickAsync(new() { Timeout = 90_000 });

        // The result badge reads "<passed>/<total> passed".
        var badge = Page.Locator("text=/\\d+\\/\\d+ passed/");
        await Expect(badge).ToBeVisibleAsync(new() { Timeout = 30_000 });
        var badgeText = (await badge.First.InnerTextAsync()).Trim();

        // No export may be reported MISSING in the results grid.
        var missing = await Page.GetByText("MISSING").CountAsync();
        Assert.That(missing, Is.Zero, $"{missing} wrapped export(s) did not resolve. Badge: '{badgeText}'");

        // And passed count must equal total count (Radzen renders the badge text uppercased).
        var m = Regex.Match(badgeText, @"(\d+)/(\d+)\s+passed", RegexOptions.IgnoreCase);
        Assert.That(m.Success, Is.True, $"Unexpected badge text: '{badgeText}'");
        Assert.That(m.Groups[1].Value, Is.EqualTo(m.Groups[2].Value), $"Not all checks passed: '{badgeText}'");
    }
}
