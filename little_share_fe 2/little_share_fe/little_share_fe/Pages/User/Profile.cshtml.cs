using little_share_fe.DTOs.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class ProfileModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public UserProfileDto Profile { get; set; } = new();

        [BindProperty]
        public UpdateProfileDto Input { get; set; } = new();

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        // ✅ FIX: Expose Configuration để dùng trong Razor view
        public IConfiguration Configuration => _configuration;

        public class UpdateProfileDto
        {
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
        }

        public ProfileModel(IHttpClientFactory httpClientFactory, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _environment = environment;
        }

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
                var response = await client.GetAsync($"{apiUrl}/api/users/profile");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Profile = JsonSerializer.Deserialize<UserProfileDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    Input.FullName = Profile.FullName;
                    Input.PhoneNumber = Profile.PhoneNumber;
                }

                return Page();
            }
            catch
            {
                return RedirectToPage("/User/Home");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                string? avatarUrl = null;

                // Handle avatar upload
                if (AvatarFile != null && AvatarFile.Length > 0)
                {
                    // Validate file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(AvatarFile.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        TempData["ErrorMessage"] = "Chỉ chấp nhận file ảnh (JPG, PNG, GIF).";
                        return await OnGetAsync();
                    }

                    if (AvatarFile.Length > 5 * 1024 * 1024) // 5MB
                    {
                        TempData["ErrorMessage"] = "Kích thước file không được vượt quá 5MB.";
                        return await OnGetAsync();
                    }

                    // Upload avatar using multipart form
                    using var formContent = new MultipartFormDataContent();
                    using var fileContent = new StreamContent(AvatarFile.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(AvatarFile.ContentType);
                    formContent.Add(fileContent, "avatar", AvatarFile.FileName);

                    var uploadResponse = await client.PostAsync($"{apiUrl}/api/users/upload-avatar", formContent);

                    if (uploadResponse.IsSuccessStatusCode)
                    {
                        var uploadResult = await uploadResponse.Content.ReadAsStringAsync();
                        var uploadData = JsonSerializer.Deserialize<JsonElement>(uploadResult);
                        avatarUrl = uploadData.GetProperty("avatarUrl").GetString();
                        Console.WriteLine($"✅ Avatar uploaded: {avatarUrl}");
                    }
                    else
                    {
                        var errorContent = await uploadResponse.Content.ReadAsStringAsync();
                        Console.WriteLine($"❌ Upload failed: {errorContent}");
                        TempData["ErrorMessage"] = "Không thể tải lên ảnh đại diện. Vui lòng thử lại.";
                        return await OnGetAsync();
                    }
                }

                // Update profile information
                var profileData = new
                {
                    FullName = Input.FullName,
                    PhoneNumber = Input.PhoneNumber,
                    ProfileImage = avatarUrl  // null nếu không upload
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(profileData),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await client.PutAsync($"{apiUrl}/api/users/profile", content);

                if (response.IsSuccessStatusCode)
                {
                    // Cập nhật Session với tên mới
                    HttpContext.Session.SetString("UserName", Input.FullName);

                    TempData["SuccessMessage"] = avatarUrl != null
                        ? "Cập nhật thông tin và ảnh đại diện thành công!"
                        : "Cập nhật thông tin thành công!";
                    return RedirectToPage();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ Profile update failed: {errorContent}");
                    TempData["ErrorMessage"] = "Không thể cập nhật thông tin. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception in OnPostAsync: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
            }

            return await OnGetAsync();
        }
    }
}