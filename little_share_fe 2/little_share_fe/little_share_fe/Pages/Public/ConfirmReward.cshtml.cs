using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace little_share_fe.Pages.Public
{
    public class ConfirmRewardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        [BindProperty(SupportsGet = true)]
        public string QRCode { get; set; }

        public RewardInfo Reward { get; set; }
        public bool ShowSuccess { get; set; }

        public class RewardInfo
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public string RewardName { get; set; }
            public int PointsUsed { get; set; }
            public string Status { get; set; }
            public DateTime ExchangedAt { get; set; }
        }

        public ConfirmRewardModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(QRCode))
            {
                return Page();
            }

            await LoadReward();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(QRCode))
            {
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                // Gọi API để xác nhận nhận quà
                var response = await client.PostAsync(
                    $"{apiUrl}/api/rewards/confirm-collection/{Uri.EscapeDataString(QRCode)}", 
                    null
                );

                if (response.IsSuccessStatusCode)
                {
                    ShowSuccess = true;
                    await LoadReward(); // Reload để cập nhật trạng thái
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error confirming reward collection: {ex.Message}");
                return Page();
            }
        }

        private async Task LoadReward()
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];

            try
            {
                // Gọi API để lấy thông tin reward theo QR code
                var response = await client.GetAsync(
                    $"{apiUrl}/api/rewards/by-qrcode/{Uri.EscapeDataString(QRCode)}"
                );

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Reward = JsonSerializer.Deserialize<RewardInfo>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reward: {ex.Message}");
            }
        }
    }
}