using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class CreateCampaignModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        [BindProperty]
        public CreateCampaignDto Input { get; set; } = new();

        [BindProperty]                     
        public IFormFile ImageFile { get; set; }

        public bool ShowSuccess { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class CreateCampaignDto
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

        public class CreateCampaignResponse
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Message { get; set; }
        }

        public CreateCampaignModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
        }

        public IActionResult OnGet()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            // Set default values
            Input.StartDate = DateTime.Now.AddDays(7);
            Input.EndDate = DateTime.Now.AddDays(14);
            Input.MaxVolunteers = 50;
            Input.PointsReward = 100;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
          
            // Từ đây trở xuống dùng ImageFile bình thường
            if (ImageFile == null || ImageFile.Length == 0)
            {
                ErrorMessage = "Vui lòng chọn ảnh đại diện cho chiến dịch";
                return Page();
            }

            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                ErrorMessage = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToPage("/Login");
            }

            // Xử lý upload ảnh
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

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "campaigns");
                    Directory.CreateDirectory(uploadsFolder); // rút gọn

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    Input.ImageUrl = $"/uploads/campaigns/{fileName}";
                    Console.WriteLine($"Ảnh đã lưu: {Input.ImageUrl}");
                }
                catch (Exception ex)
                {
                    ErrorMessage = $"Lỗi upload ảnh: {ex.Message}";
                    return Page();
                }
            }
            else
            {
                ErrorMessage = "Vui lòng chọn ảnh đại diện cho chiến dịch";
                return Page();
            }

            // Gửi dữ liệu đến API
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

                Console.WriteLine("=== GỬI DỮ LIỆU ĐẾN API ===");
                Console.WriteLine($"URL: {apiUrl}/api/campaigns");
                Console.WriteLine($"Data: {jsonData}");

                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{apiUrl}/api/campaigns", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== PHẢN HỒI TỪ API ===");
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var responseOptions = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                        var campaignResponse = JsonSerializer.Deserialize<CreateCampaignResponse>(
                            responseContent,
                            responseOptions
                        );

                        if (campaignResponse != null && campaignResponse.Id > 0)
                        {
                            TempData["SuccessMessage"] = "Tạo chiến dịch thành công!";
                            return RedirectToPage("/Organization/CampaignDetail", new { id = campaignResponse.Id });
                        }
                        else
                        {
                            TempData["SuccessMessage"] = "Tạo chiến dịch thành công!";
                            return RedirectToPage("/Organization/Campaigns");
                        }
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"Lỗi parse response: {ex.Message}");
                        TempData["SuccessMessage"] = "Tạo chiến dịch thành công!";
                        return RedirectToPage("/Organization/Campaigns");
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ErrorMessage = "Bạn không có quyền thực hiện thao tác này. Vui lòng đăng nhập bằng tài khoản tổ chức.";
                    return Page();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    ErrorMessage = "Tài khoản của bạn không có quyền tạo chiến dịch.";
                    return Page();
                }
                else
                {
                    ErrorMessage = $"Tạo chiến dịch thất bại. Mã lỗi: {response.StatusCode}. Chi tiết: {responseContent}";
                    return Page();
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"=== LỖI KẾT NỐI ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Lỗi kết nối đến API: {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== LỖI KHÁC ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return Page();
            }
        }
    }
}