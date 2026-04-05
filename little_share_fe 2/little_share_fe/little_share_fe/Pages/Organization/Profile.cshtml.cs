using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class ProfileModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public OrganizationProfileDto Profile { get; set; } = new();

        [BindProperty]
        public UpdateProfileDto Input { get; set; } = new();

        public class OrganizationProfileDto
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
        }

        public class UpdateProfileDto
        {
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
        }

        public ProfileModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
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
                    Profile = JsonSerializer.Deserialize<OrganizationProfileDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    Input.FullName = Profile.FullName;
                    Input.PhoneNumber = Profile.PhoneNumber;
                }

                return Page();
            }
            catch
            {
                return RedirectToPage("/Organization/Dashboard");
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
                var updateData = new
                {
                    FullName = Input.FullName,
                    PhoneNumber = Input.PhoneNumber
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(updateData),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await client.PutAsync($"{apiUrl}/api/users/profile", content);

                if (response.IsSuccessStatusCode)
                {
                    // Cập nhật Session với tên mới
                    HttpContext.Session.SetString("UserName", Input.FullName);

                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToPage();
                }
                else
                {
                    TempData["ErrorMessage"] = "Không thể cập nhật thông tin. Vui lòng thử lại.";
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
            }

            return await OnGetAsync();
        }
    }
}
