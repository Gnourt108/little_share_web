using little_share_api.DTOs.AuthDTO;
using little_share_api.Service.AuthService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var response = await _authService.Register(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var response = await _authService.Login(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("logout")]
        [Authorize] // Yêu cầu phải đăng nhập mới logout được
        public IActionResult Logout()
        {
            try
            {
                // Với JWT, server không cần lưu trữ token
                // Client sẽ tự xóa token ở phía frontend

                // Lấy thông tin user từ token (optional - để log)
                var userId = User.FindFirst("UserId")?.Value;
                var email = User.FindFirst("Email")?.Value;

                Console.WriteLine($"User {email} (ID: {userId}) đã đăng xuất");

                return Ok(new
                {
                    success = true,
                    message = "Đăng xuất thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi đăng xuất",
                    error = ex.Message
                });
            }
        }
    }
}
