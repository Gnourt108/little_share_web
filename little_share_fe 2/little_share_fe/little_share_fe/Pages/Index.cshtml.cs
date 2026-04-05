using little_share_fe.DTOs.CampaignDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace little_share_fe.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<CampaignDto> FeaturedCampaigns { get; set; } = new();
        public int TotalCampaigns { get; set; }
        public int TotalVolunteers { get; set; }

        public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            // If already logged in, redirect to appropriate dashboard
            var token = HttpContext.Session.GetString("Token");
            if (!string.IsNullOrEmpty(token))
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role == "User")
                {
                    Response.Redirect("/User/Home");
                    return;
                }
                else if (role == "Organization")
                {
                    Response.Redirect("/Organization/Dashboard");
                    return;
                }
            }

            // Load featured campaigns for public
            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];

                var response = await client.GetAsync($"{apiUrl}/api/campaigns");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var campaigns = JsonSerializer.Deserialize<List<CampaignDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    FeaturedCampaigns = campaigns.Take(6).ToList();
                    TotalCampaigns = campaigns.Count;
                    TotalVolunteers = campaigns.Sum(c => c.CurrentVolunteers);
                }
            }
            catch
            {
                // Fail silently, show empty page
            }
        }
    }
}