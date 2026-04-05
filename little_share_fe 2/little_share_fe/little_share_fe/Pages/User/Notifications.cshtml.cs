using little_share_fe.DTOs.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class NotificationsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<NotificationDto> Notifications { get; set; } = new();

        public NotificationsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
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
                var response = await client.GetAsync($"{apiUrl}/api/users/notifications");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Notifications = JsonSerializer.Deserialize<List<NotificationDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }
                else
                {
                    // Mock data
                    Notifications = new List<NotificationDto>
                    {
                        new NotificationDto
                        {
                            Id = 1,
                            Title = "Đăng ký được duyệt",
                            Message = "Đăng ký của bạn cho chiến dịch 'Cùng Em Đến Trường' đã được phê duyệt!",
                            Type = "Approved",
                            IsRead = false,
                            CreatedAt = DateTime.Now.AddHours(-2)
                        }
                    };
                }

                return Page();
            }
            catch
            {
                return Page();
            }
        }

        public async Task<IActionResult> OnPostMarkReadAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                await client.PostAsync($"{apiUrl}/api/users/notifications/{id}/read", null);
            }
            catch { }

            return RedirectToPage();
        }
    }
}