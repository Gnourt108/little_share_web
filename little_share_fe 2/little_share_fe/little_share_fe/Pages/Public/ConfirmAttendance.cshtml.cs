using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace little_share_fe.Pages.Public
{
    public class ConfirmAttendanceModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        [BindProperty(SupportsGet = true)]
        public string QRCode { get; set; }

        public RegistrationInfo Registration { get; set; }
        public bool ShowSuccess { get; set; }
        public int PointsAdded { get; set; }

        public class RegistrationInfo
        {
            public int Id { get; set; }
            public string VolunteerName { get; set; }
            public string VolunteerImage { get; set; }
            public int VolunteerId { get; set; }
            public string CampaignTitle { get; set; }
            public string RoleName { get; set; }
            public string Shift { get; set; }
            public DateTime SelectedDate { get; set; }
            public string Notes { get; set; }
            public string Status { get; set; }
            public bool IsAttended { get; set; }
            public DateTime? AttendanceTime { get; set; }
            public int CampaignId { get; set; }
        }

        public ConfirmAttendanceModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Console.WriteLine($"=== ConfirmAttendance OnGetAsync ===");
            Console.WriteLine($"QRCode: {QRCode}");

            if (string.IsNullOrEmpty(QRCode))
            {
                Console.WriteLine("❌ QRCode is null or empty");
                return Page();
            }

            await LoadRegistration();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("=== ConfirmAttendance OnPostAsync ===");
            Console.WriteLine($"QRCode from property: {QRCode}");

            if (string.IsNullOrEmpty(QRCode))
            {
                Console.WriteLine("❌ QRCode is null, trying to get from query");
                QRCode = Request.Query["QRCode"].ToString();
                Console.WriteLine($"QRCode from query: {QRCode}");
            }

            if (string.IsNullOrEmpty(QRCode))
            {
                Console.WriteLine("❌ Still no QRCode");
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine($"📋 Loading registration for QRCode: {QRCode}");

                // Load registration info first
                await LoadRegistration();

                if (Registration == null)
                {
                    Console.WriteLine("❌ Registration not found");
                    return Page();
                }

                Console.WriteLine($"✅ Registration found:");
                Console.WriteLine($"   ID: {Registration.Id}");
                Console.WriteLine($"   Status: {Registration.Status}");
                Console.WriteLine($"   IsAttended: {Registration.IsAttended}");

                // Check if already attended
                if (Registration.IsAttended)
                {
                    Console.WriteLine("⚠️ Already attended");
                    return Page();
                }

                // Check if approved
                if (Registration.Status != "Approved")
                {
                    Console.WriteLine($"⚠️ Not approved. Status: {Registration.Status}");
                    return Page();
                }

                // ✅ Call PUBLIC API to mark attendance by QR code
                Console.WriteLine($"📤 Calling PUBLIC mark-attendance API for QRCode: {QRCode}");

                var response = await client.PostAsync(
                    $"{apiUrl}/api/campaigns/registrations/by-qrcode/{Uri.EscapeDataString(QRCode)}/mark-attendance",
                    null
                );

                Console.WriteLine($"📥 API Response: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"📄 Response content: {json.Substring(0, Math.Min(200, json.Length))}");

                    var result = JsonSerializer.Deserialize<JsonElement>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Get points added
                    if (result.TryGetProperty("pointsAdded", out JsonElement pointsElement))
                    {
                        PointsAdded = pointsElement.GetInt32();
                    }
                    else if (result.TryGetProperty("PointsAdded", out pointsElement))
                    {
                        PointsAdded = pointsElement.GetInt32();
                    }

                    Console.WriteLine($"✅ Attendance marked! Points: {PointsAdded}");
                    ShowSuccess = true;

                    // Reload registration to get updated status
                    await LoadRegistration();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ API Error: {response.StatusCode}");
                    Console.WriteLine($"   Content: {errorContent}");
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"   Stack: {ex.StackTrace}");
                return Page();
            }
        }

        private async Task LoadRegistration()
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine($"🔍 LoadRegistration - QRCode: {QRCode}");

                var url = $"{apiUrl}/api/campaigns/registrations/by-qrcode/{Uri.EscapeDataString(QRCode)}";
                Console.WriteLine($"   URL: {url}");

                var response = await client.GetAsync(url);
                Console.WriteLine($"   Response: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"   JSON length: {json.Length} chars");

                    Registration = JsonSerializer.Deserialize<RegistrationInfo>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (Registration != null)
                    {
                        Console.WriteLine($"✅ Registration loaded:");
                        Console.WriteLine($"   ID: {Registration.Id}");
                        Console.WriteLine($"   Volunteer: {Registration.VolunteerName}");
                        Console.WriteLine($"   Status: {Registration.Status}");
                        Console.WriteLine($"   IsAttended: {Registration.IsAttended}");
                        Console.WriteLine($"   Image: {Registration.VolunteerImage ?? "NO IMAGE"}");
                    }
                    else
                    {
                        Console.WriteLine("❌ Deserialization returned null");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Load failed: {response.StatusCode}");
                    Console.WriteLine($"   Error: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ LoadRegistration exception: {ex.Message}");
                Console.WriteLine($"   Stack: {ex.StackTrace}");
            }
        }
    }
}