using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class EditRewardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public EditRewardModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
        }

        [BindProperty]
        public UpdateRewardDto Input { get; set; } = new();

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        [BindProperty]
        public int RewardId { get; set; }

        public class RewardItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public int PointsCost { get; set; }
            public int TotalQuantity { get; set; }
            public int RemainingQuantity { get; set; }
            public string ImageUrl { get; set; }
            public string PickupLocation { get; set; }
        }

        public class UpdateRewardDto
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public int PointsCost { get; set; }
            public int TotalQuantity { get; set; }
            public int RemainingQuantity { get; set; }
            public string ImageUrl { get; set; }
            public string PickupLocation { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            RewardId = id;

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/Rewards/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var reward = JsonSerializer.Deserialize<RewardItem>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reward != null)
                    {
                        Input = new UpdateRewardDto
                        {
                            Name = reward.Name,
                            Category = reward.Category,
                            PointsCost = reward.PointsCost,
                            TotalQuantity = reward.TotalQuantity,
                            RemainingQuantity = reward.RemainingQuantity,
                            ImageUrl = reward.ImageUrl,
                            PickupLocation = reward.PickupLocation
                        };
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy quà tặng";
                        return RedirectToPage("Rewards");
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể tải thông tin quà tặng";
                    return RedirectToPage("Rewards");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tải thông tin: {ex.Message}";
                return RedirectToPage("Rewards");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            RewardId = id;

            // Validation
            if (string.IsNullOrWhiteSpace(Input.Name) ||
                string.IsNullOrWhiteSpace(Input.Category) ||
                Input.PointsCost <= 0 ||
                Input.TotalQuantity <= 0 ||
                Input.RemainingQuantity < 0 ||
                Input.RemainingQuantity > Input.TotalQuantity ||
                string.IsNullOrWhiteSpace(Input.PickupLocation))
            {
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ và chính xác thông tin";
                return Page();
            }

            // Xử lý upload ảnh mới (nếu có)
            if (ImageFile != null && ImageFile.Length > 0)
            {
                try
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        TempData["ErrorMessage"] = "Chỉ chấp nhận file ảnh định dạng JPG, PNG, GIF";
                        return Page();
                    }

                    if (ImageFile.Length > 5 * 1024 * 1024)
                    {
                        TempData["ErrorMessage"] = "Kích thước ảnh không được vượt quá 5MB";
                        return Page();
                    }

                    // Tạo tên file mới
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "rewards");
                    Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    // Xóa ảnh cũ (nếu cần)
                    if (!string.IsNullOrEmpty(Input.ImageUrl) && Input.ImageUrl.StartsWith("/uploads/"))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, Input.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            try
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                            catch
                            {
                                // Không báo lỗi nếu không xóa được ảnh cũ
                            }
                        }
                    }

                    // Cập nhật URL ảnh mới
                    Input.ImageUrl = $"/uploads/rewards/{fileName}";
                    Console.WriteLine($"Ảnh mới đã lưu: {Input.ImageUrl}");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Lỗi upload ảnh: {ex.Message}";
                    return Page();
                }
            }
            // Nếu không upload ảnh mới, giữ nguyên ảnh cũ (Input.ImageUrl đã có từ hidden field)

            // Gửi dữ liệu đến API
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(Input, jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                Console.WriteLine($"=== CẬP NHẬT QUÀ TẶNG ID: {id} ===");
                Console.WriteLine($"Data: {json}");

                var response = await client.PutAsync($"{apiUrl}/api/Rewards/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Cập nhật quà tặng thành công!";
                    return RedirectToPage("Rewards");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Lỗi PUT: {errorContent}");
                    TempData["ErrorMessage"] = $"Lỗi cập nhật: {errorContent}";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex}");
                TempData["ErrorMessage"] = $"Lỗi khi cập nhật quà tặng: {ex.Message}";
                return Page();
            }
        }
    }
}