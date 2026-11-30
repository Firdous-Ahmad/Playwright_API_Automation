
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Internal;
using Playwright_API_Automation.Base;
using Playwright_API_Automation.Models;

namespace Playwright_API_Automation.Tests
{
    public class MockingTests : BaseTest
    {
        [Test]
        public async Task Intercept_BookingUsingFulfill()
        {
            // 1. Launch browser
            var browser = await Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            try
            {
                // 2. Create browser context and page
                var context = await browser.NewContextAsync();
                var page = await context.NewPageAsync();

                // 3. Intercept the booking request
                await page.RouteAsync("**/booking/123", async route =>
                {
                    var mockBooking = new
                    {
                        firstname = "MockJohn",
                        lastname = "MockDoe",
                        totalprice = 999,
                        depositpaid = true,
                        bookingdates = new
                        {
                            checkin = "2026-12-01",
                            checkout = "2026-12-05"
                        },
                        additionalneeds = "Mock Breakfast"
                    };

                    // 4. Return mocked response
                    await route.FulfillAsync(
                        new RouteFulfillOptions
                        {
                            Status = 200,
                            ContentType = "application/json",
                            Json = mockBooking
                        });
                });

                // 5. Navigate to the intercepted API endpoint
                var response = await page.GotoAsync(
                    $"{BaseUrl}/booking/123");

                // 6. Validate response
                Assert.That(response, Is.Not.Null);
                Assert.That(response.Status, Is.EqualTo(200));

                var booking = await response.JsonAsync<Booking>();

                using (Assert.EnterMultipleScope())
                {
                    Assert.That(booking.FirstName, Is.EqualTo("MockJohn"));
                    Assert.That(booking.LastName, Is.EqualTo("MockDoe"));
                    Assert.That(booking.TotalPrice, Is.EqualTo(999));
                    Assert.That(booking.AdditionalNeeds,
                        Is.EqualTo("Mock Breakfast"));
                }

                await context.CloseAsync();
            }
            finally
            {
                await browser.CloseAsync();
            }
        }
        [Test]
        public async Task Intercept_BookingUsingContinue()
        {
            // 1. Launch browser
            var browser = await Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });
            try
            {
                // 2. Create browser context and page
                    var context = await browser.NewContextAsync();
                var page = await context.NewPageAsync();
                // 3. Intercept the booking request
                await page.RouteAsync("**/booking/1", async route =>
                {
                    // 4. Continue the request without modification
                    await route.ContinueAsync(new RouteContinueOptions {
                    
                        Url = "https://restful-booker.herokuapp.com/booking/2",
                        Method = "GET",
                        Headers = new Dictionary<string, string>
                        {
                            ["Accept"] = "application/json",
                            ["X-Test-Client"] = "Playwright",
                            ["X-Environment"] = "QA"
                        }
                    });
                });
                // 5. Navigate to the intercepted API endpoint
                var response = await page.GotoAsync(
                    $"{BaseUrl}/booking/1");

                Assert.That(response, Is.Not.Null);
                Assert.That(response.Status, Is.EqualTo(200));

                TestContext.Out.WriteLine($"Status: {response?.Status}");
                TestContext.Out.WriteLine($"URL: {response?.Url}");
                TestContext.Out.WriteLine($"Body: {await response?.TextAsync()}");

            }
            finally
            {
                await browser.CloseAsync();
            }
        }

        [Test]
        public async Task Intercept_BookingUsingAbort()
        {
            var browser = await Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions { Headless = false });

            try
            {
                var context = await browser.NewContextAsync();
                var page = await context.NewPageAsync();

                var failedRequests = new List<string>();

                page.RequestFailed += (_, request) =>
                {
                    failedRequests.Add(request.Url);
                };
                await page.RouteAsync("**/booking/1", async route =>
                {
                    await route.AbortAsync();
                });
                PlaywrightException? navigationException = null;

                IResponse? response = null;
                try
                {
                   response = await page.GotoAsync($"{BaseUrl}/booking/1");
                }
                catch (PlaywrightException ex)
                {
                    navigationException = ex;
                }

                Assert.That(response, Is.Null);
                Assert.That(navigationException, Is.Not.Null);

                TestContext.Out.WriteLine(
                    $"Navigation failed as expected: {navigationException.Message}");

                Assert.That(
                    failedRequests,
                    Does.Contain($"{BaseUrl}/booking/1"));
            }
            finally
            {
                await browser.CloseAsync();
            }
        }
    }
}
