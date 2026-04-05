using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class MyRewardsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<RewardExchangeItem> PendingExchanges { get; set; } = new();
        public List<RewardExchangeItem> ApprovedExchanges { get; set; } = new();
        public List<RewardExchangeItem> CollectedExchanges { get; set; } = new();
        public List<RewardExchangeItem> RejectedExchanges { get; set; } = new();

        public MyRewardsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class RewardExchangeItem
        {
            public int Id { get; set; }
            public string RewardName { get; set; }
            public string RewardImage { get; set; }
            public int PointsUsed { get; set; }
            public string PickupLocation { get; set; }
            public string OrganizationName { get; set; }
            public string QRCode { get; set; }
            public string Status { get; set; }
            public DateTime ExchangedAt { get; set; }
            public DateTime? CollectedAt { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine($"🔍 Fetching user reward exchanges from: {apiUrl}/api/rewards/my-exchanges");

                var response = await client.GetAsync($"{apiUrl}/api/rewards/my-exchanges");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"✅ Response: {json.Substring(0, Math.Min(200, json.Length))}...");

                    var exchanges = JsonSerializer.Deserialize<List<RewardExchangeItem>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    // Separate by status
                    PendingExchanges = exchanges.Where(e => e.Status == "Pending")
                        .OrderByDescending(e => e.ExchangedAt).ToList();

                    ApprovedExchanges = exchanges.Where(e => e.Status == "Approved")
                        .OrderByDescending(e => e.ExchangedAt).ToList();

                    CollectedExchanges = exchanges.Where(e => e.Status == "Collected")
                        .OrderByDescending(e => e.CollectedAt ?? e.ExchangedAt).ToList();

                    RejectedExchanges = exchanges.Where(e => e.Status == "Rejected")
                        .OrderByDescending(e => e.ExchangedAt).ToList();

                    Console.WriteLine($"📊 Pending: {PendingExchanges.Count}, Approved: {ApprovedExchanges.Count}, Collected: {CollectedExchanges.Count}, Rejected: {RejectedExchanges.Count}");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Error: {response.StatusCode} - {error}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

            return Page();
        }
    }
}