using little_share_fe.DTOs.AuthDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        [BindProperty]
        public LoginDto Input { get; set; } = new();

        [TempData]
        public string ErrorMessage { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        public LoginModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public void OnGet()
        {
            // Clear session if any
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            {
                HttpContext.Session.Clear();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];

                var content = new StringContent(
                    JsonSerializer.Serialize(Input),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync($"{apiUrl}/api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<AuthResponseDto>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Save to session
                    HttpContext.Session.SetString("Token", authResponse.Token);
                    HttpContext.Session.SetInt32("UserId", authResponse.UserId);
                    HttpContext.Session.SetString("UserName", authResponse.FullName);
                    HttpContext.Session.SetString("UserEmail", authResponse.Email);
                    HttpContext.Session.SetString("UserRole", authResponse.Role);
                    HttpContext.Session.SetString("UserPoints", authResponse.Points.ToString());

                    // Redirect based on role
                    if (authResponse.Role == "User")
                        return RedirectToPage("/User/Home");
                    else
                        return RedirectToPage("/Organization/Dashboard");
                }
                else
                {
                    ErrorMessage = "Email hoặc mật khẩu không đúng";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Đã xảy ra lỗi: " + ex.Message;
                return Page();
            }
        }
    }
}