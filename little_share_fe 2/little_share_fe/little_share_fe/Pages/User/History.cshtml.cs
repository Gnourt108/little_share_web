using little_share_fe.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class HistoryModel : PageModel
    {
        private readonly SessionHelper _sessionHelper;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public HistoryModel(
            SessionHelper sessionHelper,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _sessionHelper = sessionHelper;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class HistoryItem
        {
            public int Id { get; set; }
            public string RoleName { get; set; }
            public DateTime SelectedDate { get; set; }
            public string Shift { get; set; }
            public string Status { get; set; }
            public bool IsAttended { get; set; }
            public CampaignInfo Campaign { get; set; }

            // Properties để tương thích với View
            public string CampaignTitle => Campaign?.Title ?? "";
            public DateTime Date => SelectedDate;
            public int Points => Campaign?.PointsReward ?? 0;
            public string Location => Campaign?.Location ?? "";
        }

        public class CampaignInfo
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public string ImageUrl { get; set; }
            public string Location { get; set; }
            public string DetailedLocation { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int MaxVolunteers { get; set; }
            public int CurrentVolunteers { get; set; }
            public int PointsReward { get; set; }
            public string Status { get; set; }
            public bool IsUrgent { get; set; }
            public string Requirements { get; set; }
            public string NeededItems { get; set; }
            public string ContactInfo { get; set; }
            public int OrganizationId { get; set; }
            public string SponsorName { get; set; }
            public DateTime CreatedAt { get; set; }
            public string OrganizationName { get; set; }
        }


        public List<HistoryItem> Histories { get; set; } = new();
        public int TotalPoints { get; set; }

        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                Response.Redirect("/Login");
                return;
            }

            // Cập nhật điểm trong Session
            await _sessionHelper.UpdateUserPoints(HttpContext);

            // Lấy lịch sử từ API
            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync($"{apiUrl}/api/campaigns/my-registrations");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Histories = JsonSerializer.Deserialize<List<HistoryItem>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    // Tính tổng điểm từ các chiến dịch đã tham gia
                    TotalPoints = Histories
                        .Where(h => h.IsAttended)
                        .Sum(h => h.Points);
                }
                else
                {
                    Console.WriteLine($"API Error: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading history: {ex.Message}");
                Histories = new List<HistoryItem>();
                TotalPoints = 0;
            }
        }
    }
}
