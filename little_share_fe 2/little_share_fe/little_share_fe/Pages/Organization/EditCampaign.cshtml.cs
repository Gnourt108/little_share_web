using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class EditCampaignModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public EditCampaignDto Input { get; set; } = new();

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        public class EditCampaignDto
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public string ImageUrl { get; set; }
            public string Location { get; set; }
            public string DetailedLocation { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int MaxVolunteers { get; set; }
            public int PointsReward { get; set; }
            public bool IsUrgent { get; set; }
            public string Requirements { get; set; }
            public string NeededItems { get; set; }
            public string ContactInfo { get; set; }
            public string SponsorName { get; set; }
        }

        public class CampaignResponse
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
            public int PointsReward { get; set; }
            public bool IsUrgent { get; set; }
            public string Requirements { get; set; }
            public string NeededItems { get; set; }
            public string ContactInfo { get; set; }
            public string SponsorName { get; set; }
        }

        public EditCampaignModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
        }

        // ✅ OnGetAsync - Load dữ liệu campaign
        public async Task<IActionResult> OnGetAsync()
        {
            // ✅ CRITICAL: Lấy ID từ query string nếu property = 0
            if (Id == 0 && Request.Query.ContainsKey("id"))
            {
                Id = int.Parse(Request.Query["id"].ToString());
            }

            Console.WriteLine($"=== OnGetAsync - Campaign ID: {Id} ===");

            if (Id == 0)
            {
                Console.WriteLine("❌ Campaign ID is 0!");
                ErrorMessage = "ID chiến dịch không hợp lệ.";
                return RedirectToPage("/Organization/Campaigns");
            }

            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("❌ No token found in session");
                return RedirectToPage("/Login");
            }

            Console.WriteLine($"✅ Token found (first 50 chars): {token.Substring(0, Math.Min(50, token.Length))}...");

            var client = _httpClientFactory.CreateClient();
            // Token là optional cho GET campaign, nhưng vẫn gửi để authenticate
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine($"=== LOADING CAMPAIGN {Id} ===");
                Console.WriteLine($"API URL: {apiUrl}/api/campaigns/{Id}");
                Console.WriteLine($"Has Authorization Header: {client.DefaultRequestHeaders.Authorization != null}");

                var response = await client.GetAsync($"{apiUrl}/api/campaigns/{Id}");
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Status Code Number: {(int)response.StatusCode}");
                Console.WriteLine($"Response Length: {responseContent.Length} chars");

                if (responseContent.Length > 0)
                {
                    Console.WriteLine($"Response Preview: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");
                }

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var campaign = JsonSerializer.Deserialize<CampaignResponse>(responseContent, options);

                    if (campaign != null)
                    {
                        Input = new EditCampaignDto
                        {
                            Title = campaign.Title,
                            Description = campaign.Description,
                            Category = campaign.Category,
                            ImageUrl = campaign.ImageUrl,
                            Location = campaign.Location,
                            DetailedLocation = campaign.DetailedLocation,
                            StartDate = campaign.StartDate,
                            EndDate = campaign.EndDate,
                            MaxVolunteers = campaign.MaxVolunteers,
                            PointsReward = campaign.PointsReward,
                            IsUrgent = campaign.IsUrgent,
                            Requirements = campaign.Requirements ?? "",
                            NeededItems = campaign.NeededItems ?? "",
                            ContactInfo = campaign.ContactInfo,
                            SponsorName = campaign.SponsorName ?? ""
                        };

                        Console.WriteLine($"✅ Loaded: {campaign.Title}");
                        Console.WriteLine($"   ImageUrl: {campaign.ImageUrl}");
                        return Page();
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"❌ Campaign {Id} not found");
                    ErrorMessage = "Không tìm thấy chiến dịch này.";
                    return RedirectToPage("/Organization/Campaigns");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    Console.WriteLine("❌ Unauthorized - Token may be invalid");
                    ErrorMessage = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
                    return RedirectToPage("/Login");
                }
                else
                {
                    Console.WriteLine($"❌ Load failed: {response.StatusCode}");
                    ErrorMessage = $"Không thể tải thông tin chiến dịch. Mã lỗi: {response.StatusCode}";
                    return RedirectToPage("/Organization/Campaigns");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading campaign: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                ErrorMessage = $"Lỗi: {ex.Message}";
                return RedirectToPage("/Organization/Campaigns");
            }

            return Page();
        }

        // ✅ OnPostUpdateAsync - Xử lý cập nhật
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            Console.WriteLine("=== OnPostUpdateAsync CALLED ===");

            // ✅ Lấy ID từ nhiều nguồn
            var idFromProperty = Id;
            var idFromQuery = Request.Query["id"].FirstOrDefault();
            var idFromForm = Request.Form["Id"].FirstOrDefault();

            Console.WriteLine($"ID from property: {idFromProperty}");
            Console.WriteLine($"ID from query: {idFromQuery}");
            Console.WriteLine($"ID from form: {idFromForm}");

            // ✅ Ưu tiên lấy từ query string nếu property = 0
            if (idFromProperty == 0 && !string.IsNullOrEmpty(idFromQuery))
            {
                Id = int.Parse(idFromQuery);
                Console.WriteLine($"✅ Using ID from query string: {Id}");
            }

            Console.WriteLine($"Final Campaign ID: {Id}");
            Console.WriteLine($"Title: {Input.Title}");
            Console.WriteLine($"Has new image: {ImageFile != null}");

            if (Id == 0)
            {
                Console.WriteLine("❌ Campaign ID is still 0!");
                ErrorMessage = "Lỗi: Không xác định được ID chiến dịch.";
                return Page();
            }

            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                ErrorMessage = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToPage("/Login");
            }

            // ✅ Xử lý upload ảnh mới (nếu có)
            if (ImageFile != null && ImageFile.Length > 0)
            {
                try
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ErrorMessage = "Chỉ chấp nhận file ảnh định dạng JPG, PNG, GIF";
                        return Page();
                    }

                    if (ImageFile.Length > 5 * 1024 * 1024)
                    {
                        ErrorMessage = "Kích thước ảnh không được vượt quá 5MB";
                        return Page();
                    }

                    // Tạo tên file mới
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "campaigns");
                    Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // Lưu file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    // Cập nhật URL ảnh mới
                    Input.ImageUrl = $"/uploads/campaigns/{fileName}";
                    Console.WriteLine($"✅ Uploaded new image: {Input.ImageUrl}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error uploading image: {ex.Message}");
                    ErrorMessage = $"Lỗi upload ảnh: {ex.Message}";
                    return Page();
                }
            }
            else
            {
                Console.WriteLine("ℹ️ No new image uploaded, keeping old image");
            }

            // ✅ Gửi dữ liệu đến API
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };

                var jsonData = JsonSerializer.Serialize(Input, jsonOptions);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                Console.WriteLine($"📤 Sending PUT to: {apiUrl}/api/campaigns/{Id}");
                Console.WriteLine($"📦 Data: {jsonData}");

                var response = await client.PutAsync($"{apiUrl}/api/campaigns/{Id}", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"📥 Response: {response.StatusCode}");
                Console.WriteLine($"📄 Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Update thành công!");
                    TempData["SuccessMessage"] = "Cập nhật chiến dịch thành công!";
                    return RedirectToPage("/Organization/CampaignDetail", new { id = Id });
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ErrorMessage = "Bạn không có quyền chỉnh sửa chiến dịch này.";
                    return Page();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    ErrorMessage = "Không tìm thấy chiến dịch này.";
                    return Page();
                }
                else
                {
                    ErrorMessage = $"Cập nhật thất bại. Mã lỗi: {response.StatusCode}. Chi tiết: {responseContent}";
                    return Page();
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"❌ Connection error: {ex.Message}");
                ErrorMessage = $"Lỗi kết nối đến API: {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return Page();
            }
        }

        // ✅ OnPostDeleteAsync - Xử lý xóa campaign
        public async Task<IActionResult> OnPostDeleteAsync()
        {
            Console.WriteLine("=== OnPostDeleteAsync CALLED ===");
            Console.WriteLine($"Campaign ID to delete: {Id}");

            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("❌ Token is null");
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                Console.WriteLine($"📤 Sending DELETE to: {apiUrl}/api/campaigns/{Id}");

                var response = await client.DeleteAsync($"{apiUrl}/api/campaigns/{Id}");
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"📥 Response: {response.StatusCode}");
                Console.WriteLine($"📄 Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Delete thành công!");
                    TempData["SuccessMessage"] = "Đã xóa chiến dịch thành công!";
                    return RedirectToPage("/Organization/Campaigns");
                }
                else
                {
                    Console.WriteLine($"❌ Delete failed: {response.StatusCode}");
                    TempData["ErrorMessage"] = $"Không thể xóa chiến dịch. Mã lỗi: {response.StatusCode}";
                    return RedirectToPage("/Organization/CampaignDetail", new { id = Id });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                TempData["ErrorMessage"] = $"Đã xảy ra lỗi khi xóa chiến dịch: {ex.Message}";
                return RedirectToPage("/Organization/CampaignDetail", new { id = Id });
            }
        }
    }
}