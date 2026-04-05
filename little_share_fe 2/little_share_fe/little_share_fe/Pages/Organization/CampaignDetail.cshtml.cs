using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class CampaignDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public class CampaignDetail
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Category { get; set; }
            public string Status { get; set; }
            public string Location { get; set; }
            public string DetailedLocation { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string Description { get; set; }
            public string Requirements { get; set; }
            public int CurrentVolunteers { get; set; }
            public int MaxVolunteers { get; set; }
            public int PointsReward { get; set; }
            public int PendingApprovals { get; set; }
            public string ImageUrl { get; set; }
            public string NeededItems { get; set; }
            public string ContactInfo { get; set; }
            public string SponsorName { get; set; }
            public bool IsUrgent { get; set; }
        }

        public class RegistrationItem
        {
            public int Id { get; set; }
            public string VolunteerName { get; set; }  // Frontend dùng tên này
            public string VolunteerImage { get; set; } // Frontend dùng tên này
            public int VolunteerId { get; set; }
            public string RoleName { get; set; }
            public DateTime SelectedDate { get; set; }
            public string Shift { get; set; }
            public string Status { get; set; }
            public string Notes { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public DateTime RegisteredAt { get; set; }
            public bool IsAttended { get; set; }
            public DateTime? AttendanceTime { get; set; }
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public CampaignDetail Campaign { get; set; }
        public List<RegistrationItem> PendingRegistrations { get; set; } = new();
        public List<RegistrationItem> ApprovedRegistrations { get; set; } = new();

        public string ActiveTab { get; set; } = "overview";

        [TempData]
        public string SuccessMessage { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public CampaignDetailModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync(string tab = "overview")
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            ActiveTab = tab;

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                // Lấy thông tin campaign
                var response = await client.GetAsync($"{apiUrl}/api/campaigns/{Id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    Campaign = JsonSerializer.Deserialize<CampaignDetail>(content, options);

                    // Lấy danh sách registrations để hiển thị số liệu và quản lý tình nguyện viên
                    await LoadVolunteersAsync(client, apiUrl);

                    return Page();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy chiến dịch này.";
                    return RedirectToPage("/Organization/Campaigns");
                }
                else
                {
                    LoadMockData();
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy chi tiết campaign: {ex.Message}");
                LoadMockData();
                return Page();
            }
        }

        private async Task LoadVolunteersAsync(HttpClient client, string apiUrl)
        {
            try
            {
                Console.WriteLine($"📋 Loading volunteers for campaign {Id}");

                // Lấy danh sách đăng ký chờ duyệt
                var pendingResponse = await client.GetAsync($"{apiUrl}/api/campaigns/{Id}/registrations?status=pending");
                if (pendingResponse.IsSuccessStatusCode)
                {
                    var content = await pendingResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"📦 Pending response: {content.Substring(0, Math.Min(200, content.Length))}...");

                    // Parse JSON thành dynamic để xử lý mapping
                    var pendingData = JsonSerializer.Deserialize<List<JsonElement>>(content,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    PendingRegistrations = pendingData?.Select(r => new RegistrationItem
                    {
                        Id = r.GetProperty("id").GetInt32(),

                        // ✅ Map từ UserName (API) sang VolunteerName (Frontend)
                        VolunteerName = r.TryGetProperty("userName", out var userName) && userName.ValueKind != JsonValueKind.Null
                            ? userName.GetString()
                            : r.TryGetProperty("volunteerName", out var vName) && vName.ValueKind != JsonValueKind.Null
                                ? vName.GetString()
                                : "Không có tên",

                        // ✅ Map từ UserImage (API) sang VolunteerImage (Frontend)
                        VolunteerImage = r.TryGetProperty("userImage", out var userImage) && userImage.ValueKind != JsonValueKind.Null
                            ? userImage.GetString()
                            : r.TryGetProperty("volunteerImage", out var vImage) && vImage.ValueKind != JsonValueKind.Null
                                ? vImage.GetString()
                                : r.TryGetProperty("profileImage", out var pImage) && pImage.ValueKind != JsonValueKind.Null
                                    ? pImage.GetString()
                                    : null,

                        VolunteerId = r.TryGetProperty("userId", out var userId)
                            ? userId.GetInt32()
                            : r.TryGetProperty("volunteerId", out var vId)
                                ? vId.GetInt32()
                                : 0,

                        RoleName = r.GetProperty("roleName").GetString(),
                        SelectedDate = r.GetProperty("selectedDate").GetDateTime(),
                        Shift = r.GetProperty("shift").GetString(),
                        Status = r.GetProperty("status").GetString(),

                        Notes = r.TryGetProperty("notes", out var notes) && notes.ValueKind != JsonValueKind.Null
                            ? notes.GetString()
                            : "",

                        Email = r.TryGetProperty("email", out var email) && email.ValueKind != JsonValueKind.Null
                            ? email.GetString()
                            : "",

                        PhoneNumber = r.TryGetProperty("phoneNumber", out var phone) && phone.ValueKind != JsonValueKind.Null
                            ? phone.GetString()
                            : "",

                        RegisteredAt = r.TryGetProperty("registeredAt", out var regAt)
                            ? regAt.GetDateTime()
                            : DateTime.Now,

                        IsAttended = r.TryGetProperty("isAttended", out var attended)
                            ? attended.GetBoolean()
                            : false,

                        AttendanceTime = r.TryGetProperty("attendanceTime", out var attTime) && attTime.ValueKind != JsonValueKind.Null
                            ? attTime.GetDateTime()
                            : (DateTime?)null
                    }).ToList() ?? new List<RegistrationItem>();

                    Console.WriteLine($"✅ Loaded {PendingRegistrations.Count} pending registrations");
                    if (PendingRegistrations.Any())
                    {
                        var first = PendingRegistrations.First();
                        Console.WriteLine($"📦 First pending: Name={first.VolunteerName}, Image={first.VolunteerImage ?? "null"}");
                        
                        // Debug: Log all volunteer images
                        foreach (var reg in PendingRegistrations)
                        {
                            Console.WriteLine($"🖼️ Frontend received - Pending volunteer: {reg.VolunteerName} - Image: {reg.VolunteerImage ?? "NO IMAGE"}");
                        }
                    }
                }

                // Lấy danh sách đã duyệt
                var approvedResponse = await client.GetAsync($"{apiUrl}/api/campaigns/{Id}/registrations?status=approved");
                if (approvedResponse.IsSuccessStatusCode)
                {
                    var content = await approvedResponse.Content.ReadAsStringAsync();

                    var approvedData = JsonSerializer.Deserialize<List<JsonElement>>(content,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    ApprovedRegistrations = approvedData?.Select(r => new RegistrationItem
                    {
                        Id = r.GetProperty("id").GetInt32(),

                        // ✅ Map từ UserName sang VolunteerName
                        VolunteerName = r.TryGetProperty("userName", out var userName) && userName.ValueKind != JsonValueKind.Null
                            ? userName.GetString()
                            : r.TryGetProperty("volunteerName", out var vName) && vName.ValueKind != JsonValueKind.Null
                                ? vName.GetString()
                                : "Không có tên",

                        // ✅ Map từ UserImage sang VolunteerImage
                        VolunteerImage = r.TryGetProperty("userImage", out var userImage) && userImage.ValueKind != JsonValueKind.Null
                            ? userImage.GetString()
                            : r.TryGetProperty("volunteerImage", out var vImage) && vImage.ValueKind != JsonValueKind.Null
                                ? vImage.GetString()
                                : r.TryGetProperty("profileImage", out var pImage) && pImage.ValueKind != JsonValueKind.Null
                                    ? pImage.GetString()
                                    : null,

                        VolunteerId = r.TryGetProperty("userId", out var userId)
                            ? userId.GetInt32()
                            : r.TryGetProperty("volunteerId", out var vId)
                                ? vId.GetInt32()
                                : 0,

                        RoleName = r.GetProperty("roleName").GetString(),
                        SelectedDate = r.GetProperty("selectedDate").GetDateTime(),
                        Shift = r.GetProperty("shift").GetString(),
                        Status = r.GetProperty("status").GetString(),

                        Notes = r.TryGetProperty("notes", out var notes) && notes.ValueKind != JsonValueKind.Null
                            ? notes.GetString()
                            : "",

                        Email = r.TryGetProperty("email", out var email) && email.ValueKind != JsonValueKind.Null
                            ? email.GetString()
                            : "",

                        PhoneNumber = r.TryGetProperty("phoneNumber", out var phone) && phone.ValueKind != JsonValueKind.Null
                            ? phone.GetString()
                            : "",

                        RegisteredAt = r.TryGetProperty("registeredAt", out var regAt)
                            ? regAt.GetDateTime()
                            : DateTime.Now,

                        IsAttended = r.TryGetProperty("isAttended", out var attended)
                            ? attended.GetBoolean()
                            : false,

                        AttendanceTime = r.TryGetProperty("attendanceTime", out var attTime) && attTime.ValueKind != JsonValueKind.Null
                            ? attTime.GetDateTime()
                            : (DateTime?)null
                    }).ToList() ?? new List<RegistrationItem>();

                    Console.WriteLine($"✅ Loaded {ApprovedRegistrations.Count} approved registrations");
                    if (ApprovedRegistrations.Any())
                    {
                        // Debug: Log all approved volunteer images
                        foreach (var reg in ApprovedRegistrations)
                        {
                            Console.WriteLine($"🖼️ Frontend received - Approved volunteer: {reg.VolunteerName} - Image: {reg.VolunteerImage ?? "NO IMAGE"}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi lấy danh sách tình nguyện viên: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                LoadMockVolunteers();
            }
        }

        private void LoadMockData()
        {
            Campaign = new CampaignDetail
            {
                Id = Id,
                Title = "Cùng Em Đến Trường - Mùa Đông Ấm",
                Category = "Giáo dục",
                Status = "Ongoing",
                Location = "Mường Nhé, Điện Biên",
                DetailedLocation = "Trường Tiểu học Mường Nhé. Tập trung tại cổng trường lúc 7h sáng.",
                StartDate = DateTime.Parse("2025-12-10"),
                EndDate = DateTime.Parse("2025-12-15"),
                Description = "Chiến dịch mang sách vở, áo ấm đến với các em học sinh vùng cao.",
                Requirements = "Sức khỏe tốt, nhiệt tình, có thể leo núi.",
                CurrentVolunteers = 42,
                MaxVolunteers = 50,
                PointsReward = 150,
                PendingApprovals = 8
            };

            // Load mock volunteers để hiển thị số liệu
            LoadMockVolunteers();
        }

        private void LoadMockVolunteers()
        {
            Console.WriteLine("🎭 Loading MOCK volunteers with images...");
            PendingRegistrations = new List<RegistrationItem>
            {
                new RegistrationItem
                {
                    Id = 1,
                    VolunteerName = "Nguyễn Văn An",
                    Email = "nguyenvanan@gmail.com",
                    PhoneNumber = "0901234567",
                    VolunteerImage = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150&h=150&fit=crop&crop=face",
                    RoleName = "Giáo viên hỗ trợ",
                    SelectedDate = DateTime.Parse("2025-12-12"),
                    Shift = "08:00-17:00",
                    Status = "Pending",
                    Notes = "Tôi có 3 năm kinh nghiệm dạy học",
                    RegisteredAt = DateTime.Now.AddDays(-2)
                },
                new RegistrationItem
                {
                    Id = 3,
                    VolunteerName = "Lê Thị Cúc",
                    Email = "lethicuc@gmail.com",
                    PhoneNumber = "0907654321",
                    VolunteerImage = "https://images.unsplash.com/photo-1494790108755-2616b612b786?w=150&h=150&fit=crop&crop=face",
                    RoleName = "Hỗ trợ logistics",
                    SelectedDate = DateTime.Parse("2025-12-12"),
                    Shift = "08:00-12:00",
                    Status = "Pending",
                    Notes = "Có xe riêng, có thể hỗ trợ vận chuyển",
                    RegisteredAt = DateTime.Now.AddDays(-1)
                },
                new RegistrationItem
                {
                    Id = 4,
                    VolunteerName = "Phạm Minh Đức",
                    Email = "phamminhduc@gmail.com",
                    PhoneNumber = "0912345678",
                    VolunteerImage = null, // Test fallback icon
                    RoleName = "Hỗ trợ kỹ thuật",
                    SelectedDate = DateTime.Parse("2025-12-12"),
                    Shift = "13:00-17:00",
                    Status = "Pending",
                    Notes = "Có kinh nghiệm về âm thanh, ánh sáng",
                    RegisteredAt = DateTime.Now
                }
            };

            ApprovedRegistrations = new List<RegistrationItem>
            {
                new RegistrationItem
                {
                    Id = 2,
                    VolunteerName = "Trần Thị Bình",
                    Email = "tranthibinh@gmail.com",
                    PhoneNumber = "0909876543",
                    VolunteerImage = "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=150&h=150&fit=crop&crop=face",
                    RoleName = "Phát quà",
                    SelectedDate = DateTime.Parse("2025-12-13"),
                    Shift = "08:00-17:00",
                    Status = "Approved",
                    Notes = "Đã tham gia nhiều chiến dịch trước đây",
                    RegisteredAt = DateTime.Now.AddDays(-3),
                    IsAttended = true,
                    AttendanceTime = DateTime.Now.AddHours(-2)
                },
                new RegistrationItem
                {
                    Id = 5,
                    VolunteerName = "Hoàng Văn Nam",
                    Email = "hoangvannam@gmail.com",
                    PhoneNumber = "0913456789",
                    VolunteerImage = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150&h=150&fit=crop&crop=face",
                    RoleName = "Hướng dẫn viên",
                    SelectedDate = DateTime.Parse("2025-12-13"),
                    Shift = "08:00-12:00",
                    Status = "Approved",
                    Notes = "",
                    RegisteredAt = DateTime.Now.AddDays(-4),
                    IsAttended = false
                },
                new RegistrationItem
                {
                    Id = 6,
                    VolunteerName = "Nguyễn Thị Mai",
                    Email = "nguyenthimai@gmail.com",
                    PhoneNumber = "0908765432",
                    VolunteerImage = null, // Test fallback icon for approved
                    RoleName = "Y tế",
                    SelectedDate = DateTime.Parse("2025-12-13"),
                    Shift = "08:00-17:00",
                    Status = "Approved",
                    Notes = "Có bằng sơ cấp cứu",
                    RegisteredAt = DateTime.Now.AddDays(-5),
                    IsAttended = true,
                    AttendanceTime = DateTime.Now.AddHours(-1)
                }
            };
            
            Console.WriteLine($"🎭 Mock data loaded: {PendingRegistrations.Count} pending, {ApprovedRegistrations.Count} approved");
            foreach (var reg in PendingRegistrations.Concat(ApprovedRegistrations))
            {
                Console.WriteLine($"🖼️ Mock volunteer: {reg.VolunteerName} - Image: {reg.VolunteerImage ?? "NO IMAGE"}");
            }
        }

        public async Task<IActionResult> OnPostApproveAsync(int registrationId)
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
                    $"{apiUrl}/api/campaigns/registrations/{registrationId}/approve",
                    null
                );

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đã duyệt đăng ký thành công!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Approve failed: {errorContent}");
                    TempData["ErrorMessage"] = "Không thể duyệt đăng ký. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi duyệt đăng ký: {ex.Message}");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
            }

            return RedirectToPage(new { Id, tab = "volunteers" });
        }

        public async Task<IActionResult> OnPostRejectAsync(int registrationId)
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
                    $"{apiUrl}/api/campaigns/registrations/{registrationId}/reject",
                    null
                );

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đã từ chối đăng ký!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Reject failed: {errorContent}");
                    TempData["ErrorMessage"] = "Không thể từ chối đăng ký. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi từ chối đăng ký: {ex.Message}");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
            }

            return RedirectToPage(new { Id, tab = "volunteers" });
        }
    }
}