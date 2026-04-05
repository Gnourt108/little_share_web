using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class CampaignsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public class CampaignListItem
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Category { get; set; }
            public string Status { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int CurrentVolunteers { get; set; }
            public int MaxVolunteers { get; set; }
            public string Location { get; set; }
            public string ImageUrl { get; set; }
            public bool HasSponsor { get; set; }
        }

        public List<CampaignListItem> Campaigns { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchQuery { get; set; }

        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = "All";

        [TempData]
        public string SuccessMessage { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public CampaignsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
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
                Console.WriteLine("=== GỌI API LẤY DANH SÁCH CHIẾN DỊCH ===");
                Console.WriteLine($"URL: {apiUrl}/api/campaigns");
                Console.WriteLine($"Token: {token.Substring(0, Math.Min(20, token.Length))}...");

                // Gọi API để lấy danh sách campaigns
                var response = await client.GetAsync($"{apiUrl}/api/campaigns");

                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var allCampaigns = JsonSerializer.Deserialize<List<CampaignListItem>>(responseContent, options)
                                      ?? new List<CampaignListItem>();

                    Console.WriteLine($"Đã deserialize {allCampaigns.Count} chiến dịch");

                    // Áp dụng filter theo SearchQuery
                    if (!string.IsNullOrEmpty(SearchQuery))
                    {
                        allCampaigns = allCampaigns
                            .Where(c => c.Title.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    // Áp dụng filter theo Status
                    if (StatusFilter != "All")
                    {
                        allCampaigns = allCampaigns
                            .Where(c => c.Status.Equals(StatusFilter, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    Campaigns = allCampaigns;
                }
                else
                {
                    ErrorMessage = $"Không thể tải danh sách chiến dịch. Mã lỗi: {response.StatusCode}";
                    Campaigns = new List<CampaignListItem>();
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"=== LỖI KẾT NỐI ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Lỗi kết nối API: {ex.Message}";
                Campaigns = new List<CampaignListItem>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"=== LỖI PHÂN TÍCH JSON ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Lỗi phân tích dữ liệu: {ex.Message}";
                Campaigns = new List<CampaignListItem>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== LỖI KHÁC ===");
                Console.WriteLine(ex.ToString());
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                Campaigns = new List<CampaignListItem>();
            }

            return Page();
        }
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);

                var response = await client.DeleteAsync($"{apiUrl}/api/campaigns/{id}");

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Xóa chiến dịch thành công!";
                }
                else
                {
                    ErrorMessage = "Không thể xóa chiến dịch. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting campaign: {ex.Message}");
                ErrorMessage = "Đã xảy ra lỗi khi xóa chiến dịch.";
            }

            return RedirectToPage();
        }

    }
}