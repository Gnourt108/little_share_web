using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class AttendanceModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AttendanceModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class OngoingCampaign
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }

        public class AttendanceItem
        {
            public int Id { get; set; }
            public string VolunteerName { get; set; }
            public string VolunteerImage { get; set; }
            public string Email { get; set; }           
            public string PhoneNumber { get; set; }     
            public int VolunteerId { get; set; }
            public string RoleName { get; set; }
            public string Shift { get; set; }
            public bool IsAttended { get; set; }
            public DateTime? AttendanceTime { get; set; }
            public string QRCode { get; set; }
            public DateTime SelectedDate { get; set; }
        }

        public class RegistrationDto
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public string UserImage { get; set; }
            public string Email { get; set; }          
            public string PhoneNumber { get; set; }    
            public int UserId { get; set; }
            public string RoleName { get; set; }
            public string Shift { get; set; }
            public bool IsAttended { get; set; }
            public DateTime? AttendanceTime { get; set; }
            public string QRCode { get; set; }
            public DateTime SelectedDate { get; set; }
        }

        public List<OngoingCampaign> OngoingCampaigns { get; set; } = new();
        public List<AttendanceItem> Attendances { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? CampaignId { get; set; }

        [BindProperty]
        public string QRCodeInput { get; set; }

        public bool ShowQRResult { get; set; }
        public AttendanceItem QRResult { get; set; }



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
                // Lấy danh sách chiến dịch đang diễn ra
                var campaignsResponse = await client.GetAsync($"{apiUrl}/api/campaigns");
                if (campaignsResponse.IsSuccessStatusCode)
                {
                    var json = await campaignsResponse.Content.ReadAsStringAsync();
                    var allCampaigns = JsonSerializer.Deserialize<List<OngoingCampaign>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Lọc các chiến dịch đang diễn ra (từ hôm nay trở đi)
                    OngoingCampaigns = allCampaigns?
                        .Where(c => c.EndDate >= DateTime.Today)
                        .OrderBy(c => c.StartDate)
                        .ToList() ?? new List<OngoingCampaign>();
                }

                // Nếu đã chọn chiến dịch, lấy danh sách đăng ký
                if (CampaignId.HasValue)
                {
                    await LoadAttendancesAsync(client, apiUrl);
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading attendance: {ex.Message}");
                TempData["ErrorMessage"] = "Không thể tải dữ liệu điểm danh";
                return Page();
            }
        }

        private async Task LoadAttendancesAsync(HttpClient client, string apiUrl)
        {
            var registrationsResponse = await client.GetAsync(
                $"{apiUrl}/api/campaigns/{CampaignId.Value}/registrations?status=Approved");

            if (registrationsResponse.IsSuccessStatusCode)
            {
                var json = await registrationsResponse.Content.ReadAsStringAsync();
                var registrations = JsonSerializer.Deserialize<List<RegistrationDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                Attendances = registrations?.Select(reg => new AttendanceItem
                {
                    Id = reg.Id,
                    VolunteerName = reg.UserName,
                    VolunteerImage = reg.UserImage,
                    Email = reg.Email,                   
                    PhoneNumber = reg.PhoneNumber,       
                    VolunteerId = reg.UserId,
                    RoleName = reg.RoleName,
                    Shift = reg.Shift,
                    IsAttended = reg.IsAttended,
                    AttendanceTime = reg.AttendanceTime,
                    QRCode = reg.QRCode,
                    SelectedDate = reg.SelectedDate
                }).ToList() ?? new List<AttendanceItem>();

            }
        }

        public async Task<IActionResult> OnPostAttendAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                var response = await client.PostAsync(
                    $"{apiUrl}/api/campaigns/registrations/{id}/mark-attendance", null);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<JsonElement>(json);

                    var pointsAdded = result.GetProperty("pointsAdded").GetInt32();
                    TempData["SuccessMessage"] = $"Điểm danh thành công! Tình nguyện viên được cộng {pointsAdded} điểm.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể điểm danh. Vui lòng thử lại.";
                }

                // Load lại dữ liệu thay vì redirect
                await LoadCampaignsAndAttendancesAsync(client, apiUrl);
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking attendance: {ex.Message}");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi điểm danh.";

                await LoadCampaignsAndAttendancesAsync(client, apiUrl);
                return Page();
            }
        }

        public async Task<IActionResult> OnPostScanQRAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            // Load campaigns trước
            await LoadCampaignsAsync(client, apiUrl);

            if (string.IsNullOrWhiteSpace(QRCodeInput))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập mã QR";
                if (CampaignId.HasValue)
                {
                    await LoadAttendancesAsync(client, apiUrl);
                }
                return Page();
            }

            if (!CampaignId.HasValue)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn chiến dịch trước khi quét QR";
                return Page();
            }

            try
            {
                // Tìm registration theo QR code
                var registrationsResponse = await client.GetAsync(
                    $"{apiUrl}/api/campaigns/{CampaignId.Value}/registrations?status=Approved");

                if (registrationsResponse.IsSuccessStatusCode)
                {
                    var json = await registrationsResponse.Content.ReadAsStringAsync();
                    var registrations = JsonSerializer.Deserialize<List<RegistrationDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var matchedReg = registrations?.FirstOrDefault(r => r.QRCode == QRCodeInput);

                    if (matchedReg != null)
                    {
                        // Điểm danh
                        var attendResponse = await client.PostAsync(
                            $"{apiUrl}/api/campaigns/registrations/{matchedReg.Id}/mark-attendance", null);

                        if (attendResponse.IsSuccessStatusCode)
                        {
                            var resultJson = await attendResponse.Content.ReadAsStringAsync();
                            var result = JsonSerializer.Deserialize<JsonElement>(resultJson);
                            var pointsAdded = result.GetProperty("pointsAdded").GetInt32();

                            QRResult = new AttendanceItem
                            {
                                Id = matchedReg.Id,
                                VolunteerName = matchedReg.UserName,
                                VolunteerImage = matchedReg.UserImage,
                                Email = matchedReg.Email,                
                                PhoneNumber = matchedReg.PhoneNumber,    
                                VolunteerId = matchedReg.UserId,
                                RoleName = matchedReg.RoleName,
                                Shift = matchedReg.Shift,
                                QRCode = QRCodeInput
                            };
                            ShowQRResult = true;
                            TempData["SuccessMessage"] = $"Điểm danh thành công! Tình nguyện viên được cộng {pointsAdded} điểm.";
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Không thể điểm danh. Có thể đã điểm danh rồi.";
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy mã QR này trong danh sách đăng ký.";
                    }
                }

                // Load lại danh sách sau khi điểm danh
                await LoadAttendancesAsync(client, apiUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scanning QR: {ex.Message}");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi quét mã QR.";

                if (CampaignId.HasValue)
                {
                    await LoadAttendancesAsync(client, apiUrl);
                }
            }

            // Clear QR input sau khi xử lý
            QRCodeInput = string.Empty;
            return Page();
        }

        private async Task LoadCampaignsAsync(HttpClient client, string apiUrl)
        {
            var campaignsResponse = await client.GetAsync($"{apiUrl}/api/campaigns");
            if (campaignsResponse.IsSuccessStatusCode)
            {
                var json = await campaignsResponse.Content.ReadAsStringAsync();
                var allCampaigns = JsonSerializer.Deserialize<List<OngoingCampaign>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                OngoingCampaigns = allCampaigns?
                    .Where(c => c.EndDate >= DateTime.Today)
                    .OrderBy(c => c.StartDate)
                    .ToList() ?? new List<OngoingCampaign>();
            }
        }

        private async Task LoadCampaignsAndAttendancesAsync(HttpClient client, string apiUrl)
        {
            await LoadCampaignsAsync(client, apiUrl);

            if (CampaignId.HasValue)
            {
                await LoadAttendancesAsync(client, apiUrl);
            }
        }
    }
}