using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class HistoryDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public HistoryDetailModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class RegistrationDetail
        {
            // Thông tin đăng ký
            public int Id { get; set; }
            public string RoleName { get; set; }
            public DateTime SelectedDate { get; set; }
            public string Shift { get; set; }
            public string Status { get; set; }
            public string Notes { get; set; }
            public bool IsAttended { get; set; }
            public DateTime? AttendanceTime { get; set; }
            public string QRCode { get; set; }
            public DateTime RegisteredAt { get; set; }
            
            // Thông tin chiến dịch
            public string CampaignTitle { get; set; }
            public string CampaignDescription { get; set; }
            public string Location { get; set; }
            public string DetailedLocation { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int PointsReward { get; set; }
            public string Category { get; set; }
            public string ImageUrl { get; set; }
            public string Requirements { get; set; }
            public string ContactInfo { get; set; }
            
            // Thông tin tổ chức
            public string OrganizationName { get; set; }
            public string OrganizationPhone { get; set; }
            public string OrganizationEmail { get; set; }
        }

        public RegistrationDetail Detail { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync($"{apiUrl}/api/campaigns/my-registrations/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Detail = JsonSerializer.Deserialize<RegistrationDetail>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    return RedirectToPage("/User/History");
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading detail: {ex.Message}");
                return RedirectToPage("/User/History");
            }
        }
    }
}