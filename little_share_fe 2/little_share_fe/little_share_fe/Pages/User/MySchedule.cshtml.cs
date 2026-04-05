using little_share_fe.DTOs.CampaignDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class MyScheduleModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<ScheduleItemDto> PendingSchedules { get; set; } = new();
        public List<ScheduleItemDto> ApprovedSchedules { get; set; } = new();
        public List<ScheduleItemDto> RejectedSchedules { get; set; } = new();
        public string SelectedQRCode { get; set; }

        public MyScheduleModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync(string qr = null)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("❌ No token found - redirecting to login");
                return RedirectToPage("/Login");
            }

            Console.WriteLine($"✅ Token found");
            SelectedQRCode = qr;

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var fullUrl = $"{apiUrl}/api/campaigns/my-registrations";

            Console.WriteLine($"🌐 Calling API: {fullUrl}");

            try
            {
                var response = await client.GetAsync(fullUrl);

                Console.WriteLine($"📡 Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"📦 Response JSON: {json.Substring(0, Math.Min(200, json.Length))}...");

                    if (string.IsNullOrEmpty(json) || json == "[]")
                    {
                        Console.WriteLine("⚠️ API returned empty array");
                        return Page();
                    }

                    var registrations = JsonSerializer.Deserialize<List<CampaignRegistrationDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    Console.WriteLine($"✅ Deserialized {registrations?.Count ?? 0} registrations");

                    if (registrations != null && registrations.Any())
                    {
                        var allSchedules = registrations.Select(r => new ScheduleItemDto
                        {
                            Id = r.Id,
                            CampaignTitle = r.Campaign?.Title ?? "Không có tiêu đề",
                            RoleName = r.RoleName ?? "Không xác định",
                            SelectedDate = r.SelectedDate,
                            Shift = r.Shift ?? "Không xác định",
                            Status = r.Status,
                            QRCode = r.QRCode ?? "",
                            PointsReward = r.Campaign?.PointsReward ?? 0,
                            Location = r.Campaign?.Location ?? "Chưa xác định",
                            Notes = r.Notes,
                            RegisteredAt = r.RegisteredAt
                        }).ToList();

                        // Sort by status priority and date
                        PendingSchedules = allSchedules
                            .Where(s => s.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(s => s.SelectedDate)
                            .ToList();

                        ApprovedSchedules = allSchedules
                            .Where(s => s.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(s => s.SelectedDate)
                            .ToList();

                        RejectedSchedules = allSchedules
                            .Where(s => s.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(s => s.RegisteredAt)
                            .ToList();

                        Console.WriteLine($"✅ Pending: {PendingSchedules.Count}, Approved: {ApprovedSchedules.Count}, Rejected: {RejectedSchedules.Count}");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ API Error: {response.StatusCode} - {errorContent}");
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"❌ Stack Trace: {ex.StackTrace}");
                return Page();
            }
        }
    }
}