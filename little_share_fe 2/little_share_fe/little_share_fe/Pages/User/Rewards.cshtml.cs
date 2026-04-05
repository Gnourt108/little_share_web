using little_share_fe.DTOs.RewardDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.User
{
    public class RewardsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<RewardDto> Rewards { get; set; } = new();
        public int UserPoints { get; set; }
        public RewardDto SelectedReward { get; set; }
        public bool ShowSuccess { get; set; }
        public string QRCode { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? RewardId { get; set; }

        public RewardsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            UserPoints = int.Parse(HttpContext.Session.GetString("UserPoints") ?? "0");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/rewards");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Rewards = JsonSerializer.Deserialize<List<RewardDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                return Page();
            }
            catch
            {
                // Mock data for demo
                Rewards = new List<RewardDto>
                {
                    new RewardDto { Id = 1, Name = "Gấu bông", Category = "Đồ lưu niệm", PointsCost = 200,
                        TotalQuantity = 50, RemainingQuantity = 20, ImageUrl = "https://via.placeholder.com/300",
                        PickupLocation = "123 ABC, Q1, HCM" },
                    new RewardDto { Id = 2, Name = "Voucher 50k", Category = "Voucher", PointsCost = 100,
                        TotalQuantity = 100, RemainingQuantity = 50, ImageUrl = "https://via.placeholder.com/300",
                        PickupLocation = "456 XYZ, Q3, HCM" }
                };
                return Page();
            }
        }

        public async Task<IActionResult> OnPostExchangeAsync(int rewardId)
        {
            var token = HttpContext.Session.GetString("Token");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(new { RewardId = rewardId }),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync($"{apiUrl}/api/rewards/exchange", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<RewardExchangeResponseDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    QRCode = result.QRCode;
                    UserPoints -= result.PointsUsed;
                    HttpContext.Session.SetString("UserPoints", UserPoints.ToString());
                    ShowSuccess = true;
                }

                await OnGetAsync();
                return Page();
            }
            catch
            {
                await OnGetAsync();
                return Page();
            }
        }
    }
}