using little_share_fe.DTOs.CampaignDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Net;

namespace little_share_fe.Pages.User
{
    public class ScheduleDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ScheduleItemDto Schedule { get; set; }

        public ScheduleDetailModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync(string qr)
        {
            if (string.IsNullOrEmpty(qr))
            {
                return RedirectToPage("/User/MySchedule");
            }

            // Try to get token from session (if logged in)
            var token = HttpContext.Session.GetString("Token");

            // If no token, still allow viewing (public QR scan)
            if (!string.IsNullOrEmpty(token))
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var apiUrl = _configuration["ApiSettings:BaseUrl"];

                try
                {
                    // Get user's registrations
                    var response = await client.GetAsync($"{apiUrl}/api/campaigns/my-registrations");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var registrations = JsonSerializer.Deserialize<List<CampaignRegistrationDto>>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (registrations != null)
                        {
                            // Find the registration with matching QR code
                            var registration = registrations.FirstOrDefault(r =>
                                r.QRCode != null && r.QRCode.Equals(qr, StringComparison.OrdinalIgnoreCase));

                            if (registration != null)
                            {
                                Schedule = new ScheduleItemDto
                                {
                                    Id = registration.Id,
                                    CampaignTitle = registration.Campaign?.Title ?? "Không có tiêu đề",
                                    RoleName = registration.RoleName ?? "Không xác định",
                                    SelectedDate = registration.SelectedDate,
                                    Shift = registration.Shift ?? "Không xác định",
                                    Status = registration.Status,
                                    QRCode = registration.QRCode ?? "",
                                    PointsReward = registration.Campaign?.PointsReward ?? 0,
                                    Location = registration.Campaign?.Location ?? "Chưa xác định",
                                    Notes = registration.Notes,
                                    RegisteredAt = registration.RegisteredAt
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error fetching schedule: {ex.Message}");
                }
            }

            return Page();
        }

        /// <summary>
        /// Lấy URL đầy đủ của website để tạo QR code có thể quét được
        /// </summary>
        public string GetFullUrl()
        {
            var request = HttpContext.Request;
            var scheme = request.Scheme; // http hoặc https
            var host = request.Host.Value; // localhost:7069 hoặc IP:port
            
            return $"{scheme}://{host}";
        }
    }
}