using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace little_share_fe.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Xóa tất cả session
            HttpContext.Session.Clear();
            
            // Có thể redirect ngay ở đây hoặc để JavaScript xử lý
            // return RedirectToPage("/Index");
            
            // Hoặc để trang hiển thị và JavaScript sẽ xử lý
            return Page();
        }
    }
}
