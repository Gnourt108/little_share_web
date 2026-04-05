using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class VolunteersModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public VolunteersModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class VolunteerItem
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public int Points { get; set; }
            public int CampaignsJoined { get; set; }
            public string ProfileImage { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public List<VolunteerItem> Volunteers { get; set; } = new();
        public int TotalVolunteers { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                // Lấy danh sách tất cả tình nguyện viên
                var response = await client.GetAsync($"{apiUrl}/api/users/volunteers");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Volunteers = JsonSerializer.Deserialize<List<VolunteerItem>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<VolunteerItem>();
                    
                    TotalVolunteers = Volunteers.Count;
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading volunteers: {ex.Message}");
                TempData["ErrorMessage"] = "Không thể tải danh sách tình nguyện viên";
                return Page();
            }
        }
    }
}
