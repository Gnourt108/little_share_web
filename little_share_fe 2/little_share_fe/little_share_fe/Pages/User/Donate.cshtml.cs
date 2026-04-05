using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using little_share_fe.DTOs.DonationDtos;
using little_share_fe.Helpers;

namespace little_share_fe.Pages.User
{
    public class DonateModel : PageModel
    {
        private readonly ApiHelper _apiHelper;

        [BindProperty]
        public CreateDonationDto Input { get; set; } = new();

        public bool ShowSuccess { get; set; }
        public int EstimatedPoints { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public DonateModel(ApiHelper apiHelper)
        {
            _apiHelper = apiHelper;
        }

        public IActionResult OnGet()
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            Input.Quantity = 1;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            try
            {
                var result = await _apiHelper.PostAsync<CreateDonationDto, DonationResponseDto>(
                    "api/Donations",
                    Input,
                    useAuth: true
                );

                if (result != null)
                {
                    EstimatedPoints = result.EstimatedPoints;
                    ShowSuccess = true;

                    // Reset form
                    Input = new CreateDonationDto { Quantity = 1 };
                }
                else
                {
                    ErrorMessage = "Quyên góp thất bại. Vui lòng thử lại.";
                }

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Đã xảy ra lỗi: " + ex.Message;
                return Page();
            }
        }
    }
}
