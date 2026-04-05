using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class DashboardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public DashboardStats Stats { get; set; } = new();
        public List<OrganizationCampaignDto> Campaigns { get; set; } = new();

        [TempData]
        public string ErrorMessage { get; set; }

        public DashboardModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            var organizationId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(token) || !organizationId.HasValue)
            {
                RedirectToPage("/Login");
                return;
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine("=== DASHBOARD: GỌI API LẤY CAMPAIGNS ===");
                Console.WriteLine($"URL: {apiUrl}/api/campaigns");
                Console.WriteLine($"Organization ID: {organizationId}");

                // Get campaigns
                var campaignsResponse = await client.GetAsync($"{apiUrl}/api/campaigns");

                var responseContent = await campaignsResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Status Code: {campaignsResponse.StatusCode}");
                Console.WriteLine($"Response: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

                if (campaignsResponse.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var allCampaigns = JsonSerializer.Deserialize<List<OrganizationCampaignDto>>(responseContent, options)
                                      ?? new List<OrganizationCampaignDto>();

                    Console.WriteLine($"Tổng số campaigns từ API: {allCampaigns.Count}");

                    // Lọc campaigns theo OrganizationId
                    Campaigns = allCampaigns.Where(c => c.OrganizationId == organizationId.Value).ToList();

                    Console.WriteLine($"Campaigns của tổ chức {organizationId}: {Campaigns.Count}");

                    // Calculate stats
                    Stats.TotalCampaigns = Campaigns.Count;
                    Stats.TotalVolunteers = Campaigns.Sum(c => c.CurrentVolunteers);
                    Stats.TotalPointsGiven = Campaigns.Sum(c => c.CurrentVolunteers * c.PointsReward);
                    Stats.TotalSponsors = Campaigns.Count(c => !string.IsNullOrEmpty(c.SponsorName));

                    Console.WriteLine($"Stats - Campaigns: {Stats.TotalCampaigns}, Volunteers: {Stats.TotalVolunteers}");
                }
                else
                {
                    ErrorMessage = $"Không thể tải dữ liệu. Mã lỗi: {campaignsResponse.StatusCode}";
                    Console.WriteLine($"API Error: {responseContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== LỖI DASHBOARD ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
            }
        }
    }

    public class DashboardStats
    {
        public int TotalVolunteers { get; set; }
        public int TotalCampaigns { get; set; }
        public int TotalSponsors { get; set; }
        public int TotalPointsGiven { get; set; }
    }

    public class OrganizationCampaignDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CurrentVolunteers { get; set; }
        public int MaxVolunteers { get; set; }
        public int PointsReward { get; set; }
        public string SponsorName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OrganizationId { get; set; }
        public string Location { get; set; }
    }
}