using little_share_fe.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace little_share_fe.Pages.Organization
{
    public class DonationsManagementModel : PageModel
    {
        private readonly ApiHelper _apiHelper;

        public DonationsManagementModel(ApiHelper apiHelper)
        {
            _apiHelper = apiHelper;
        }

        public class DonationItem
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public string DonationType { get; set; }
            public string Category { get; set; }
            public int Quantity { get; set; }
            public string Condition { get; set; }
            public int EstimatedPoints { get; set; }
            public string Status { get; set; }
            public DateTime DonatedAt { get; set; }
        }

        public List<DonationItem> Donations { get; set; } = new();
        public string DebugMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                Console.WriteLine("Fetching all donations...");
                Donations = await _apiHelper.GetAsync<List<DonationItem>>(
                    "api/Donations",
                    useAuth: true
                ) ?? new List<DonationItem>();

                DebugMessage = $"Loaded {Donations.Count} donations";
                Console.WriteLine(DebugMessage);
            }
            catch (Exception ex)
            {
                DebugMessage = $"Error: {ex.Message}";
                Console.WriteLine($"Error loading donations: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = $"Lỗi khi tải dữ liệu: {ex.Message}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                var response = await _apiHelper.PostAsync<object, object>(
                    $"api/Donations/confirm/{id}",
                    new { },
                    useAuth: true
                );

                if (response != null)
                {
                    TempData["SuccessMessage"] = "✅ Đã xác nhận quyên góp và tặng điểm cho tình nguyện viên!";
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Không thể xác nhận quyên góp!";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error confirming donation: {ex.Message}");
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                var response = await _apiHelper.PostAsync<object, object>(
                    $"api/Donations/reject/{id}",
                    new { },
                    useAuth: true
                );

                if (response != null)
                {
                    TempData["SuccessMessage"] = "✅ Đã từ chối quyên góp!";
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Không thể từ chối quyên góp!";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error rejecting donation: {ex.Message}");
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}