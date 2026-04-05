using little_share_fe.DTOs.CampaignDtos;
using little_share_fe.DTOs.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages
{
    public class HomeModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<CampaignDto> Campaigns { get; set; } = new();
        public List<CampaignDto> UrgentCampaigns { get; set; } = new();
        public UserProfileDto UserProfile { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Category { get; set; } = "Tất cả";

        [BindProperty(SupportsGet = true)]
        public string Search { get; set; } = "";

        public HomeModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check authentication
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                // Get user profile
                var profileResponse = await client.GetAsync($"{apiUrl}/api/users/profile");
                if (profileResponse.IsSuccessStatusCode)
                {
                    var json = await profileResponse.Content.ReadAsStringAsync();
                    UserProfile = JsonSerializer.Deserialize<UserProfileDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Update session points
                    HttpContext.Session.SetString("UserPoints", UserProfile.Points.ToString());
                }

                // Get campaigns
                var campaignUrl = $"{apiUrl}/api/campaigns";
                if (Category != "Tất cả")
                    campaignUrl += $"?category={Category}";
                if (!string.IsNullOrEmpty(Search))
                    campaignUrl += (Category != "Tất cả" ? "&" : "?") + $"search={Search}";

                var campaignsResponse = await client.GetAsync(campaignUrl);
                if (campaignsResponse.IsSuccessStatusCode)
                {
                    var json = await campaignsResponse.Content.ReadAsStringAsync();
                    Campaigns = JsonSerializer.Deserialize<List<CampaignDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    UrgentCampaigns = Campaigns.Where(c => c.IsUrgent).Take(6).ToList();
                }

                return Page();
            }
            catch (Exception)
            {
                return RedirectToPage("/Login");
            }
        }
    }
}