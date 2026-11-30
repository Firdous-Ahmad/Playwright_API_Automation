
using System.Text.Json;
using Playwright_API_Automation.Models;

namespace Playwright_API_Automation.TestData
{
    public static class BookingTestData
    {
        private static readonly string FilePath =
            Path.Combine(
                TestContext.CurrentContext.WorkDirectory,
                "TestData",
                "BookingTestData.json");

        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        private static Dictionary<string, Booking> LoadTestData()
        {
            string json = File.ReadAllText(FilePath);

            return JsonSerializer.Deserialize<Dictionary<string, Booking>>(
                json, JsonOptions)
                ?? throw new InvalidOperationException(
                    "Unable to load booking test data.");
        }

        public static Booking GetValidBooking()
        {
            return LoadTestData()["ValidBooking"];
        }

        public static Booking GetUpdatedBooking()
        {
            return LoadTestData()["UpdatedBooking"];
        }
    }
}
