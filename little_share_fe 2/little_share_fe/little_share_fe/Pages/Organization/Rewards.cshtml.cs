using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class RewardsManagementModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public RewardsManagementModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
        }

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

        public class ExchangeOrder
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public string RewardName { get; set; }
            public string QRCode { get; set; }
            public string Status { get; set; }
            public int PointsUsed { get; set; }
            public DateTime ExchangedAt { get; set; }
        }

        [BindProperty]
        public CreateRewardDto Input { get; set; } = new();

        [BindProperty]
        public int? EditingRewardId { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        public List<RewardItem> Rewards { get; set; } = new();
        public List<ExchangeOrder> Orders { get; set; } = new();

        public class CreateRewardDto
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public int PointsCost { get; set; }
            public int TotalQuantity { get; set; }
            public string ImageUrl { get; set; }
            public string PickupLocation { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            await LoadDataAsync(token);
            return Page();
        }

        private async Task LoadDataAsync(string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                // Load rewards
                var rewardsResponse = await client.GetAsync($"{apiUrl}/api/Rewards/organization");
                if (rewardsResponse.IsSuccessStatusCode)
                {
                    var rewardsJson = await rewardsResponse.Content.ReadAsStringAsync();
                    Rewards = JsonSerializer.Deserialize<List<RewardItem>>(rewardsJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                // Load exchanges
                var exchangesResponse = await client.GetAsync($"{apiUrl}/api/Rewards/exchanges");
                if (exchangesResponse.IsSuccessStatusCode)
                {
                    var exchangesJson = await exchangesResponse.Content.ReadAsStringAsync();
                    Orders = JsonSerializer.Deserialize<List<ExchangeOrder>>(exchangesJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tải dữ liệu: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            // Kiểm tra validation cơ bản trước
            if (string.IsNullOrWhiteSpace(Input.Name) ||
                string.IsNullOrWhiteSpace(Input.Category) ||
                Input.PointsCost <= 0 ||
                Input.TotalQuantity <= 0 ||
                string.IsNullOrWhiteSpace(Input.PickupLocation))
            {
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin";
                await LoadDataAsync(token);
                return Page();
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
                        TempData["ErrorMessage"] = "Chỉ chấp nhận file ảnh định dạng JPG, PNG, GIF";
                        await LoadDataAsync(token);
                        return Page();
                    }

                    if (ImageFile.Length > 5 * 1024 * 1024)
                    {
                        TempData["ErrorMessage"] = "Kích thước ảnh không được vượt quá 5MB";
                        await LoadDataAsync(token);
                        return Page();
                    }

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "rewards");
                    Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    Input.ImageUrl = $"/uploads/rewards/{fileName}";
                    Console.WriteLine($"Ảnh đã lưu: {Input.ImageUrl}");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Lỗi upload ảnh: {ex.Message}";
                    await LoadDataAsync(token);
                    return Page();
                }
            }
            else if (!EditingRewardId.HasValue)
            {
                // Bắt buộc phải có ảnh khi tạo mới
                TempData["ErrorMessage"] = "Vui lòng chọn ảnh cho quà tặng";
                await LoadDataAsync(token);
                return Page();
            }
            else if (EditingRewardId.HasValue && string.IsNullOrEmpty(Input.ImageUrl))
            {
                // Khi edit mà không upload ảnh mới, cần lấy ảnh cũ
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                try
                {
                    var response = await client.GetAsync($"{apiUrl}/api/Rewards/{EditingRewardId.Value}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var reward = JsonSerializer.Deserialize<RewardItem>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (reward != null)
                        {
                            Input.ImageUrl = reward.ImageUrl;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi lấy ảnh cũ: {ex.Message}");
                }
            }

            // Gửi dữ liệu đến API
            var apiClient = _httpClientFactory.CreateClient();
            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
            apiClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(Input, jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                Console.WriteLine($"=== GỬI DỮ LIỆU ===");
                Console.WriteLine($"Editing ID: {EditingRewardId}");
                Console.WriteLine($"Data: {json}");

                HttpResponseMessage response;
                if (EditingRewardId.HasValue)
                {
                    // Update existing reward
                    response = await apiClient.PutAsync($"{apiBaseUrl}/api/Rewards/{EditingRewardId.Value}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["SuccessMessage"] = "Cập nhật quà tặng thành công!";
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Lỗi PUT: {errorContent}");
                        TempData["ErrorMessage"] = $"Lỗi cập nhật: {errorContent}";
                    }
                }
                else
                {
                    // Create new reward
                    response = await apiClient.PostAsync($"{apiBaseUrl}/api/Rewards", content);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["SuccessMessage"] = "Thêm quà tặng thành công!";
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Lỗi POST: {errorContent}");
                        TempData["ErrorMessage"] = $"Lỗi tạo mới: {errorContent}";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex}");
                TempData["ErrorMessage"] = $"Lỗi khi lưu quà tặng: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int rewardId)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.DeleteAsync($"{apiUrl}/api/Rewards/{rewardId}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Xóa quà tặng thành công!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Không thể xóa: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa quà tặng: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostConfirmExchangeAsync(string qrCode)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var dto = new { QRCode = qrCode };
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{apiUrl}/api/Rewards/confirm-collection", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"Đã xác nhận trao quà cho mã {qrCode}";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn đổi quà";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xác nhận: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetEditAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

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
                        EditingRewardId = id;
                        Input = new CreateRewardDto
                        {
                            Name = reward.Name,
                            Category = reward.Category,
                            PointsCost = reward.PointsCost,
                            TotalQuantity = reward.TotalQuantity,
                            ImageUrl = reward.ImageUrl,
                            PickupLocation = reward.PickupLocation
                        };
                    }
                }

                await LoadDataAsync(token);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tải thông tin quà tặng: {ex.Message}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostApproveExchangeAsync(int exchangeId)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var dto = new { ExchangeId = exchangeId };
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{apiUrl}/api/Rewards/approve-exchange", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đã duyệt đơn đổi quà thành công!";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Lỗi: {error}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi duyệt đơn: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectExchangeAsync(int exchangeId)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var dto = new { ExchangeId = exchangeId, Reason = "Không đủ điều kiện" };
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{apiUrl}/api/Rewards/reject-exchange", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đã từ chối đơn đổi quà!";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Lỗi: {error}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi từ chối đơn: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}