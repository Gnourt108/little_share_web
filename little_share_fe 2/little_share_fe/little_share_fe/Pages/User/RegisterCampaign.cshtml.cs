using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Net.Sockets;

namespace little_share_fe.Pages.User
{
    public class RegisterCampaignModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        [BindProperty(SupportsGet = true)]
        public int CampaignId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string RoleName { get; set; } = "Tình nguyện viên";

        [BindProperty]
        public RegisterCampaignInput Input { get; set; } = new();

        public CampaignDetailDto Campaign { get; set; }
        public bool ShowSuccess { get; set; }
        public string QRCode { get; set; }
        public string QRCodeImageUrl { get; set; }
        public int RegistrationId { get; set; }
        public string ErrorMessage { get; set; }

        public class RegisterCampaignInput
        {
            public DateTime SelectedDate { get; set; }
            public string Shift { get; set; }
            public string Notes { get; set; }
        }

        public class CampaignDetailDto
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
            public string OrganizationName { get; set; }
            public string SponsorName { get; set; }
        }

        public RegisterCampaignModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // Phương thức lấy IP local của máy
        private string GetLocalIPAddress()
        {
            try
            {
                // Ưu tiên lấy từ configuration nếu có
                var configuredUrl = _configuration["AppSettings:PublicUrl"];
                if (!string.IsNullOrEmpty(configuredUrl))
                {
                    return configuredUrl;
                }

                // Nếu không có trong config, tự động detect IP
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return $"http://{ip}:{Request.Host.Port}";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting local IP: {ex.Message}");
            }
            
            // Fallback to Request.Host
            return $"{Request.Scheme}://{Request.Host}";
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
                var response = await client.GetAsync($"{apiUrl}/api/campaigns/{CampaignId}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy chiến dịch";
                    return RedirectToPage("/User/Home");
                }

                var json = await response.Content.ReadAsStringAsync();
                Campaign = JsonSerializer.Deserialize<CampaignDetailDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Input.SelectedDate = Campaign.StartDate.Date;

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading campaign: {ex.Message}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải thông tin chiến dịch";
                return RedirectToPage("/User/Home");
            }
        }

        public async Task<IActionResult> OnPostAsync()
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
                Console.WriteLine($"🔔 Starting registration - CampaignId: {CampaignId}, RoleName: {RoleName}");

                // Load campaign details
                var campaignResponse = await client.GetAsync($"{apiUrl}/api/campaigns/{CampaignId}");
                if (campaignResponse.IsSuccessStatusCode)
                {
                    var json = await campaignResponse.Content.ReadAsStringAsync();
                    Campaign = JsonSerializer.Deserialize<CampaignDetailDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    ErrorMessage = "Không tìm thấy chiến dịch";
                    return Page();
                }

                // Validate input
                if (string.IsNullOrEmpty(Input.Shift))
                {
                    ErrorMessage = "Vui lòng chọn ca làm việc";
                    return Page();
                }

                var registerData = new
                {
                    campaignId = CampaignId,
                    roleName = RoleName,
                    selectedDate = Input.SelectedDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    shift = Input.Shift,
                    notes = Input.Notes ?? ""
                };

                Console.WriteLine($"📤 Sending registration data: {JsonSerializer.Serialize(registerData)}");

                var content = new StringContent(
                    JsonSerializer.Serialize(registerData),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync($"{apiUrl}/api/campaigns/register", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"📥 Response Status: {response.StatusCode}");
                Console.WriteLine($"📥 Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Registration successful!");

                    var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                    
                    if (result.TryGetProperty("registrationId", out JsonElement regIdElement))
                    {
                        RegistrationId = regIdElement.GetInt32();
                    }
                    
                    if (result.TryGetProperty("qrCode", out JsonElement qrElement))
                    {
                        QRCode = qrElement.GetString();
                    }

                    // Lấy URL từ API response
                    string qrUrl = "";
                    if (result.TryGetProperty("qrCodeUrl", out JsonElement urlElement))
                    {
                        qrUrl = urlElement.GetString();
                    }
                    else
                    {
                        // Fallback: tạo URL nếu API không trả về
                        var baseUrl = GetLocalIPAddress();
                        qrUrl = $"{baseUrl}/Public/ConfirmAttendance?QRCode={Uri.EscapeDataString(QRCode)}";
                    }
                    
                    Console.WriteLine($"🔗 QR URL from API: {qrUrl}");
                    
                    // Tạo QR code image với URL đầy đủ
                    QRCodeImageUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=300x300&data={Uri.EscapeDataString(qrUrl)}";

                    ShowSuccess = true;
                    TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng chờ tổ chức phê duyệt.";

                    return Page();
                }
                else
                {
                    Console.WriteLine($"❌ Registration failed: {responseContent}");

                    try
                    {
                        var errorObj = JsonSerializer.Deserialize<JsonElement>(responseContent);
                        if (errorObj.TryGetProperty("message", out JsonElement messageElement))
                        {
                            ErrorMessage = messageElement.GetString();
                        }
                        else
                        {
                            ErrorMessage = "Đăng ký thất bại. Vui lòng thử lại.";
                        }
                    }
                    catch
                    {
                        ErrorMessage = $"Đăng ký thất bại: {responseContent}";
                    }

                    return Page();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"❌ Stack Trace: {ex.StackTrace}");
                ErrorMessage = "Đã xảy ra lỗi khi đăng ký. Vui lòng thử lại.";
                return Page();
            }
        }
    }
}