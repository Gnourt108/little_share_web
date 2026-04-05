using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class ReportsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ReportsModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class ReportItem
        {
            public int Id { get; set; }
            public string CampaignName { get; set; }
            public string CampaignCategory { get; set; }
            public decimal TotalExpense { get; set; }
            public int VolunteersCount { get; set; }
            public int AveragePoints { get; set; }
            public DateTime LastUpdated { get; set; }
            public int ExpensesCount { get; set; }
            public int ImagesCount { get; set; }
        }

        public class CampaignOption
        {
            public int Id { get; set; }
            public string Title { get; set; }
        }

        public List<ReportItem> Reports { get; set; } = new();
        public List<SelectListItem> CampaignOptions { get; set; } = new();

        [BindProperty]
        public CreateReportDto Input { get; set; } = new();

        public class CreateReportDto
        {
            public int CampaignId { get; set; }
            public decimal TotalExpense { get; set; }
            public int VolunteersCount { get; set; }
            public int AveragePoints { get; set; }
            public string Description { get; set; }
        }

        // Thống kê
        public class MonthlyStatistics
        {
            public int Year { get; set; }
            public int TotalCampaigns { get; set; }
            public List<MonthlyData> MonthlyData { get; set; }
            public List<int> AvailableYears { get; set; }
        }

        public class MonthlyData
        {
            public int Month { get; set; }
            public int Count { get; set; }
            public string MonthName { get; set; }
        }

        public MonthlyStatistics Statistics { get; set; }

        [BindProperty(SupportsGet = true)]
        public int SelectedYear { get; set; } = DateTime.Now.Year;

        [TempData]
        public string SuccessMessage { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                Response.Redirect("/Login");
                return;
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                // Lấy danh sách báo cáo
                var reportsResponse = await client.GetAsync($"{apiUrl}/api/reports");
                if (reportsResponse.IsSuccessStatusCode)
                {
                    var json = await reportsResponse.Content.ReadAsStringAsync();
                    Reports = JsonSerializer.Deserialize<List<ReportItem>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                // Lấy danh sách chiến dịch để tạo báo cáo
                // Lấy danh sách chiến dịch của organization hiện tại
                var campaignsResponse = await client.GetAsync($"{apiUrl}/api/campaigns/my-campaigns");

                if (campaignsResponse.IsSuccessStatusCode)
                {
                    var json = await campaignsResponse.Content.ReadAsStringAsync();
                    var campaigns = JsonSerializer.Deserialize<List<CampaignOption>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                    
                    CampaignOptions = campaigns.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Title
                    }).ToList();
                }

                // Lấy thống kê
                var statsResponse = await client.GetAsync($"{apiUrl}/api/campaigns/statistics/monthly?year={SelectedYear}");
                if (statsResponse.IsSuccessStatusCode)
                {
                    var json = await statsResponse.Content.ReadAsStringAsync();
                    Statistics = JsonSerializer.Deserialize<MonthlyStatistics>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reports: {ex.Message}");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var content = new StringContent(
                    JsonSerializer.Serialize(Input),
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync($"{apiUrl}/api/reports", content);

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Tạo báo cáo thành công!";
                }
                else
                {
                    ErrorMessage = "Không thể tạo báo cáo. Vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating report: {ex.Message}");
                ErrorMessage = "Đã xảy ra lỗi khi tạo báo cáo.";
            }

            return RedirectToPage();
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
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.DeleteAsync($"{apiUrl}/api/reports/{id}");

                if (response.IsSuccessStatusCode)
                {
                    SuccessMessage = "Xóa báo cáo thành công!";
                }
                else
                {
                    ErrorMessage = "Không thể xóa báo cáo.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting report: {ex.Message}");
                ErrorMessage = "Đã xảy ra lỗi khi xóa báo cáo.";
            }

            return RedirectToPage();
        }
    }
}
