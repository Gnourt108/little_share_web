using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace little_share_fe.Pages.Organization
{
    public class ReportDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ReportDetailModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public class ReportDetail
        {
            public int Id { get; set; }
            public string CampaignName { get; set; }
            public string CampaignCategory { get; set; }
            public decimal TotalExpense { get; set; }
            public int VolunteersCount { get; set; }
            public int AveragePoints { get; set; }
            public string Description { get; set; }
            public DateTime CampaignStartDate { get; set; }
            public DateTime CampaignEndDate { get; set; }
            public DateTime LastUpdated { get; set; }
            public string BannerImage { get; set; }
            public List<Expense> Expenses { get; set; }
            public List<ReportImage> Images { get; set; }
        }

        public class Expense
        {
            public string Category { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class ReportImage
        {
            public string ImageUrl { get; set; }
            public string Caption { get; set; }
        }

        public ReportDetail Detail { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["ApiSettings:BaseUrl"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync($"{apiUrl}/api/reports/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Detail = JsonSerializer.Deserialize<ReportDetail>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    return RedirectToPage("/Organization/Reports");
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading report detail: {ex.Message}");
                return RedirectToPage("/Organization/Reports");
            }
        }
    }
}
