using little_share_api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public UsersController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            Console.WriteLine($"📋 GetProfile - UserId: {userId}, Role: {userRole}");

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                Console.WriteLine($"❌ User not found in Users table: {userId}");
                return NotFound();
            }

            Console.WriteLine($"✅ Found user: {user.FullName}");

            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.Points,
                user.CampaignsJoined,
                user.DonationsCount,
                user.ProfileImage
            });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                Console.WriteLine($"📝 Updating profile for UserId: {userId}");
                Console.WriteLine($"📝 New FullName: {dto.FullName}");
                Console.WriteLine($"📝 New PhoneNumber: {dto.PhoneNumber}");

                var user = await _context.Users.FindAsync(userId);

                if (user == null)
                {
                    Console.WriteLine($"❌ User not found: {userId}");
                    return NotFound(new { message = "Không tìm thấy người dùng" });
                }

                Console.WriteLine($"📝 Old FullName: {user.FullName}");
                Console.WriteLine($"📝 Old PhoneNumber: {user.PhoneNumber}");

                // Cập nhật thông tin
                if (!string.IsNullOrWhiteSpace(dto.FullName))
                    user.FullName = dto.FullName;

                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                    user.PhoneNumber = dto.PhoneNumber;

                // Cập nhật avatar nếu có
                if (!string.IsNullOrEmpty(dto.ProfileImage))
                {
                    user.ProfileImage = dto.ProfileImage;
                    Console.WriteLine($"📸 Updated ProfileImage: {dto.ProfileImage}");
                }

                var changes = await _context.SaveChangesAsync();
                Console.WriteLine($"✅ SaveChanges completed. Changes: {changes}");
                Console.WriteLine($"✅ Updated FullName: {user.FullName}");

                return Ok(new
                {
                    message = "Cập nhật thông tin thành công",
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.Points,
                    user.CampaignsJoined,
                    user.DonationsCount,
                    user.ProfileImage
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating profile: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return BadRequest(new { message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost("upload-avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile avatar)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                Console.WriteLine($"📸 Uploading avatar for UserId: {userId}");

                if (avatar == null || avatar.Length == 0)
                {
                    Console.WriteLine("❌ No file uploaded");
                    return BadRequest(new { message = "Không có file được tải lên" });
                }

                // Validate file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    Console.WriteLine($"❌ Invalid file extension: {fileExtension}");
                    return BadRequest(new { message = "Chỉ chấp nhận file ảnh (JPG, PNG, GIF)" });
                }

                if (avatar.Length > 5 * 1024 * 1024) // 5MB
                {
                    Console.WriteLine($"❌ File too large: {avatar.Length} bytes");
                    return BadRequest(new { message = "Kích thước file không được vượt quá 5MB" });
                }

                // Tạo thư mục uploads/avatars nếu chưa có
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                    Console.WriteLine($"📁 Created directory: {uploadsPath}");
                }

                // Xóa avatar cũ nếu có
                var existingUser = await _context.Users.FindAsync(userId);
                if (existingUser != null && !string.IsNullOrEmpty(existingUser.ProfileImage))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, existingUser.ProfileImage.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                        Console.WriteLine($"🗑️ Deleted old avatar: {oldFilePath}");
                    }
                }

                // Tạo tên file unique
                var fileName = $"{userId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Lưu file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }

                Console.WriteLine($"✅ Avatar saved: {filePath}");

                // Trả về URL
                var avatarUrl = $"/uploads/avatars/{fileName}";
                
                return Ok(new { avatarUrl });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error uploading avatar: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Lỗi khi tải lên ảnh đại diện" });
            }
        }

        public class UpdateProfileDto
        {
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public string? ProfileImage { get; set; }
        }

        [HttpGet("volunteers")]
        [Authorize(Roles = "Organization")]
        public async Task<IActionResult> GetAllVolunteers()
        {
            try
            {
                Console.WriteLine("📋 Getting all volunteers");

                var volunteers = await _context.Users
                    .Where(u => u.Role == "User")
                    .OrderByDescending(u => u.CreatedAt)
                    .Select(u => new
                    {
                        u.Id,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.Points,
                        u.CampaignsJoined,
                        u.ProfileImage,
                        u.CreatedAt
                    })
                    .ToListAsync();

                Console.WriteLine($"✅ Found {volunteers.Count} volunteers");

                return Ok(volunteers);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error getting volunteers: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("notifications")]
        public async Task<IActionResult> GetNotifications()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

            return Ok(notifications);
        }

        [HttpPost("notifications/{id}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return NotFound();

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
