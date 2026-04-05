using little_share_api.Data;
using little_share_api.DTOs.CampaignDTO;
using little_share_api.Service.CampaignService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;
        private readonly AppDbContext _context;

        public CampaignsController(ICampaignService campaignService, AppDbContext context)
        {
            _campaignService = campaignService;
            _context = context;
        }

        // GET: api/campaigns
        [HttpGet]
        public async Task<IActionResult> GetAllCampaigns([FromQuery] string? category = null, [FromQuery] string? search = null)
        {
            var campaigns = await _campaignService.GetAllCampaigns(category, search);
            return Ok(campaigns);
        }

        // GET: api/campaigns/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCampaignById(int id)
        {
            var campaign = await _campaignService.GetCampaignById(id);
            if (campaign == null)
                return NotFound(new { message = "Không tìm thấy chiến dịch" });

            return Ok(campaign);
        }

        // POST: api/campaigns
        [Authorize(Roles = "Organization")]
        [HttpPost]
        public async Task<IActionResult> CreateCampaign([FromBody] CreateCampaignDto dto)
        {
            try
            {
                var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                Console.WriteLine($"Creating campaign for OrganizationId: {organizationId}");

                var campaign = await _campaignService.CreateCampaign(organizationId, dto);
                Console.WriteLine($"Campaign created with ID: {campaign.Id}");

                return CreatedAtAction(nameof(GetCampaignById), new { id = campaign.Id }, campaign);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Controller Error: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/campaigns/5
        [Authorize(Roles = "Organization")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCampaign(int id, [FromBody] CreateCampaignDto dto)
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var campaign = await _campaignService.UpdateCampaign(id, organizationId, dto);

            if (campaign == null)
                return NotFound(new { message = "Không tìm thấy chiến dịch hoặc bạn không có quyền chỉnh sửa" });

            return Ok(campaign);
        }

        // DELETE: api/campaigns/5
        [Authorize(Roles = "Organization")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampaign(int id)
        {
            try
            {
                var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                Console.WriteLine($"Deleting campaign {id} for OrganizationId: {organizationId}");

                var result = await _campaignService.DeleteCampaign(id, organizationId);

                if (!result)
                    return NotFound(new { message = "Không tìm thấy chiến dịch hoặc bạn không có quyền xóa" });

                return Ok(new { message = "Xóa chiến dịch thành công" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Controller Error: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/campaigns/test-users - Debug endpoint để kiểm tra user images
        [HttpGet("test-users")]
        public async Task<IActionResult> TestUserImages()
        {
            try
            {
                var users = await _context.Users
                    .Take(10)
                    .Select(u => new
                    {
                        u.Id,
                        u.FullName,
                        u.Email,
                        u.ProfileImage,
                        HasImage = !string.IsNullOrEmpty(u.ProfileImage)
                    })
                    .ToListAsync();

                Console.WriteLine($"🔍 Found {users.Count} users for testing:");
                foreach (var user in users)
                {
                    Console.WriteLine($"👤 User: {user.FullName} - Image: {user.ProfileImage ?? "NO IMAGE"} - HasImage: {user.HasImage}");
                }

                return Ok(users);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error testing users: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/campaigns/update-test-images - Cập nhật ảnh test cho users
        [HttpPost("update-test-images")]
        public async Task<IActionResult> UpdateTestImages()
        {
            try
            {
                var testImages = new[]
                {
                    "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150&h=150&fit=crop&crop=face",
                    "https://images.unsplash.com/photo-1494790108755-2616b612b786?w=150&h=150&fit=crop&crop=face",
                    "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=150&h=150&fit=crop&crop=face",
                    "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150&h=150&fit=crop&crop=face",
                    "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=150&h=150&fit=crop&crop=face"
                };

                var users = await _context.Users
                    .Where(u => u.Role == "User")
                    .Take(5)
                    .ToListAsync();

                for (int i = 0; i < users.Count && i < testImages.Length; i++)
                {
                    users[i].ProfileImage = testImages[i];
                    Console.WriteLine($"🖼️ Updated {users[i].FullName} with image: {testImages[i]}");
                }

                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = $"Updated {users.Count} users with test images",
                    users = users.Select(u => new { u.Id, u.FullName, u.ProfileImage })
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating test images: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/campaigns/5/registrations
        [Authorize(Roles = "Organization")]
        [HttpGet("{id}/registrations")]
        public async Task<IActionResult> GetCampaignRegistrations(int id, [FromQuery] string? status = null)
        {
            try
            {
                Console.WriteLine($"📋 Getting registrations for campaign {id}, status: {status}");

                // ✅ Kiểm tra campaign tồn tại
                var campaign = await _context.Campaigns.FindAsync(id);
                if (campaign == null)
                {
                    return NotFound(new { message = "Không tìm thấy chiến dịch" });
                }

                // ✅ Query với Include User để lấy avatar
                var query = _context.CampaignRegistrations
                    .Include(r => r.User)  // Include để lấy thông tin volunteer
                    .Where(r => r.CampaignId == id);

                // ✅ Filter theo status nếu có
                if (!string.IsNullOrEmpty(status) && status.ToLower() != "all")
                {
                    query = query.Where(r => r.Status.ToLower() == status.ToLower());
                }

                // ✅ Select với mapping đúng tên field như frontend expect
                var registrations = await query
                    .OrderByDescending(r => r.RegisteredAt)
                    .Select(r => new
                    {
                        r.Id,
                        r.UserId,
                        // ✅ Mapping đúng với frontend: UserName và UserImage
                        UserName = r.User.FullName,      // Frontend expect UserName
                        UserImage = r.User.ProfileImage, // Frontend expect UserImage

                        // Các field khác giữ nguyên
                        Email = r.User.Email,
                        PhoneNumber = r.User.PhoneNumber,
                        RoleName = r.RoleName,
                        r.SelectedDate,
                        r.Shift,
                        r.Status,
                        r.Notes,
                        r.RegisteredAt,
                        r.IsAttended,
                        r.AttendanceTime,
                        r.QRCode
                    })
                    .ToListAsync();

                Console.WriteLine($"✅ Found {registrations.Count} registrations");

                // Log sample data để debug
                if (registrations.Any())
                {
                    var first = registrations.First();
                    Console.WriteLine($"📦 Sample: UserName={first.UserName}, UserImage={first.UserImage ?? "null"}");
                    
                    // Debug: Log tất cả volunteer images
                    foreach (var reg in registrations.Take(5)) // Chỉ log 5 đầu tiên
                    {
                        Console.WriteLine($"🖼️ API returning: {reg.UserName} - Image: {reg.UserImage ?? "NO IMAGE"}");
                    }
                }

                return Ok(registrations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error getting registrations: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/campaigns/registrations/5/approve
        [Authorize(Roles = "Organization")]
        [HttpPost("registrations/{registrationId}/approve")]
        public async Task<IActionResult> ApproveRegistration(int registrationId)
        {
            var result = await _campaignService.ApproveCampaignRegistration(registrationId);
            if (!result)
                return NotFound(new { message = "Không tìm thấy đăng ký" });

            return Ok(new { message = "Duyệt đăng ký thành công" });
        }

        // POST: api/campaigns/registrations/5/reject
        [Authorize(Roles = "Organization")]
        [HttpPost("registrations/{registrationId}/reject")]
        public async Task<IActionResult> RejectRegistration(int registrationId)
        {
            var result = await _campaignService.RejectCampaignRegistration(registrationId);
            if (!result)
                return NotFound(new { message = "Không tìm thấy đăng ký" });
            return Ok(new { message = "Từ chối đăng ký thành công" });
        }

        // POST: api/campaigns/register
        [Authorize(Roles = "User")]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterForCampaign([FromBody] RegisterCampaignDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var result = await _campaignService.RegisterForCampaign(userId, dto);
            if (result == null)
                return BadRequest(new { message = "Không thể đăng ký. Chiến dịch có thể đã đầy hoặc không tồn tại." });

            // Lấy thông tin user để set tên volunteer
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                result.VolunteerName = user.FullName;
            }

            return Ok(result);
        }

        // GET: api/campaigns/my-registrations
        [Authorize(Roles = "User")]
        [HttpGet("my-registrations")]
        public async Task<IActionResult> GetMyRegistrations()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                Console.WriteLine($"📋 Getting registrations for UserId: {userId}");

                var registrations = await _context.CampaignRegistrations
                    .Include(r => r.Campaign)  
                        .ThenInclude(c => c.Organization)  
                    .Include(r => r.User)  
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.RegisteredAt)
                    .Select(r => new
                    {
                        // Registration info
                        r.Id,
                        r.UserId,
                        r.CampaignId,
                        r.RoleName,
                        r.SelectedDate,
                        r.Shift,
                        r.Status,
                        r.QRCode,
                        r.Notes,
                        r.RegisteredAt,
                        r.IsAttended,
                        r.AttendanceTime,
                        UserName = r.User.FullName,
                        UserImage = r.User.ProfileImage,

                        // Campaign info (đầy đủ)
                        Campaign = new
                        {
                            r.Campaign.Id,
                            r.Campaign.Title,
                            r.Campaign.Description,
                            r.Campaign.Category,
                            r.Campaign.ImageUrl,
                            r.Campaign.Location,
                            r.Campaign.DetailedLocation,
                            r.Campaign.StartDate,
                            r.Campaign.EndDate,
                            r.Campaign.MaxVolunteers,
                            r.Campaign.CurrentVolunteers,
                            r.Campaign.PointsReward,
                            r.Campaign.Status,
                            r.Campaign.IsUrgent,
                            r.Campaign.Requirements,
                            r.Campaign.NeededItems,
                            r.Campaign.ContactInfo,
                            r.Campaign.OrganizationId,
                            r.Campaign.SponsorName,
                            r.Campaign.CreatedAt,
                            OrganizationName = r.Campaign.Organization.FullName
                        }
                    })
                    .ToListAsync();

                Console.WriteLine($"✅ Found {registrations.Count} registrations");

                // Log sample data để debug
                if (registrations.Any())
                {
                    var first = registrations.First();
                    Console.WriteLine($"📦 Sample data - Title: {first.Campaign.Title}, Date: {first.SelectedDate}, Points: {first.Campaign.PointsReward}");
                }

                return Ok(registrations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error getting registrations: {ex.Message}");
                Console.WriteLine($"❌ Stack trace: {ex.StackTrace}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/campaigns/registrations/{registrationId}/mark-attendance
        [Authorize(Roles = "Organization")]
        [HttpPost("registrations/{registrationId}/mark-attendance")]
        public async Task<IActionResult> MarkAttendance(int registrationId)
        {
            try
            {
                var registration = await _context.CampaignRegistrations
                    .Include(r => r.Campaign)
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == registrationId);

                if (registration == null)
                    return NotFound(new { message = "Không tìm thấy đăng ký" });

                if (registration.IsAttended)
                    return BadRequest(new { message = "Tình nguyện viên đã điểm danh rồi" });

                // Mark as attended
                registration.IsAttended = true;
                registration.AttendanceTime = DateTime.UtcNow;

                // Cộng điểm cho user
                registration.User.Points += registration.Campaign.PointsReward;
                registration.User.CampaignsJoined += 1;

                await _context.SaveChangesAsync();

                var result = new AttendanceResultDto
                {
                    Success = true,
                    VolunteerName = registration.User.FullName,
                    VolunteerImage = registration.User.ProfileImage,
                    VolunteerId = registration.User.Id,
                    PointsAdded = registration.Campaign.PointsReward,
                    TotalPoints = registration.User.Points,
                    Message = "Điểm danh thành công!",
                    AttendanceTime = registration.AttendanceTime.Value
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/campaigns/my-registrations/{id}
        [Authorize(Roles = "User")]
        [HttpGet("my-registrations/{id}")]
        public async Task<IActionResult> GetRegistrationDetail(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                var registration = await _context.CampaignRegistrations
                    .Include(r => r.Campaign)
                    .ThenInclude(c => c.Organization)
                    .Where(r => r.Id == id && r.UserId == userId)
                    .Select(r => new
                    {
                        // Thông tin đăng ký
                        r.Id,
                        r.RoleName,
                        SelectedDate = r.SelectedDate,
                        r.Shift,
                        r.Status,
                        r.Notes,
                        r.IsAttended,
                        AttendanceTime = r.AttendanceTime,
                        r.QRCode,
                        RegisteredAt = r.RegisteredAt,

                        // Thông tin chiến dịch
                        CampaignTitle = r.Campaign.Title,
                        CampaignDescription = r.Campaign.Description,
                        Location = r.Campaign.Location,
                        DetailedLocation = r.Campaign.DetailedLocation,
                        StartDate = r.Campaign.StartDate,
                        EndDate = r.Campaign.EndDate,
                        PointsReward = r.Campaign.PointsReward,
                        Category = r.Campaign.Category,
                        ImageUrl = r.Campaign.ImageUrl,
                        Requirements = r.Campaign.Requirements,
                        ContactInfo = r.Campaign.ContactInfo,

                        // Thông tin tổ chức
                        OrganizationName = r.Campaign.Organization.FullName,
                        OrganizationPhone = r.Campaign.Organization.PhoneNumber,
                        OrganizationEmail = r.Campaign.Organization.Email
                    })
                    .FirstOrDefaultAsync();

                if (registration == null)
                    return NotFound(new { message = "Không tìm thấy lịch sử tham gia" });

                return Ok(registration);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting registration detail: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/campaigns/my-campaigns - Lấy campaigns của organization hiện tại
        [Authorize(Roles = "Organization")]
        [HttpGet("my-campaigns")]
        public async Task<IActionResult> GetMyCampaigns()
        {
            try
            {
                var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                
                var campaigns = await _context.Campaigns
                    .Where(c => c.OrganizationId == organizationId)
                    .Select(c => new
                    {
                        c.Id,
                        c.Title
                    })
                    .ToListAsync();

                return Ok(campaigns);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting my campaigns: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/campaigns/statistics/monthly
        [Authorize(Roles = "Organization")]
        [HttpGet("statistics/monthly")]
        public async Task<IActionResult> GetMonthlyStatistics([FromQuery] int? year = null)
        {
            try
            {
                var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                // Nếu không truyền year, lấy năm hiện tại
                var selectedYear = year ?? DateTime.Now.Year;

                // Lấy tất cả chiến dịch của organization theo năm DIỄN RA (StartDate)
                var campaigns = await _context.Campaigns
                    .Where(c => c.OrganizationId == organizationId &&
                               c.StartDate.Year == selectedYear)
                    .ToListAsync();

                // Nhóm theo tháng DIỄN RA và đếm số lượng
                var monthlyData = campaigns
                    .GroupBy(c => c.StartDate.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        Count = g.Count(),
                        MonthName = new DateTime(selectedYear, g.Key, 1).ToString("MM/yyyy")
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                // Tạo data cho tất cả 12 tháng (kể cả tháng không có chiến dịch)
                var fullYearData = Enumerable.Range(1, 12)
                    .Select(month => new
                    {
                        Month = month,
                        Count = monthlyData.FirstOrDefault(m => m.Month == month)?.Count ?? 0,
                        MonthName = new DateTime(selectedYear, month, 1).ToString("MM/yyyy")
                    })
                    .ToList();

                return Ok(new
                {
                    Year = selectedYear,
                    TotalCampaigns = campaigns.Count,
                    MonthlyData = fullYearData
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting monthly statistics: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("registrations/by-qrcode/{qrCode}")]
        public async Task<IActionResult> GetRegistrationByQRCode(string qrCode)
        {
            var registration = await _campaignService.GetRegistrationByQRCode(qrCode);
            if (registration == null)
                return NotFound(new { message = "Không tìm thấy thông tin đăng ký với mã QR này" });

            return Ok(registration);
        }

        [AllowAnonymous]
        [HttpPost("registrations/by-qrcode/{qrCode}/mark-attendance")]
        public async Task<IActionResult> MarkAttendanceByQRCode(string qrCode)
        {
            Console.WriteLine($"=== Public Mark Attendance ===");
            Console.WriteLine($"QRCode: {qrCode}");

            try
            {
                // Tìm registration theo QR code
                var registration = await _context.CampaignRegistrations
                    .Include(r => r.Campaign)
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.QRCode == qrCode);

                if (registration == null)
                {
                    Console.WriteLine("❌ Registration not found");
                    return NotFound(new { message = "Không tìm thấy thông tin đăng ký với mã QR này" });
                }

                Console.WriteLine($"✅ Found registration: ID={registration.Id}, Status={registration.Status}, IsAttended={registration.IsAttended}");

                // Kiểm tra đã điểm danh chưa
                if (registration.IsAttended)
                {
                    Console.WriteLine("❌ Already attended");
                    return BadRequest(new { message = "Tình nguyện viên đã điểm danh rồi" });
                }

                // Kiểm tra đã được duyệt chưa
                if (registration.Status != "Approved")
                {
                    Console.WriteLine($"❌ Not approved. Status: {registration.Status}");
                    return BadRequest(new { message = "Đăng ký chưa được phê duyệt" });
                }

                // ✅ Mark as attended
                registration.IsAttended = true;
                registration.AttendanceTime = DateTime.UtcNow;

                // Cộng điểm cho user
                registration.User.Points += registration.Campaign.PointsReward;
                registration.User.CampaignsJoined += 1;

                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Attendance marked successfully! Points: {registration.Campaign.PointsReward}");

                var result = new AttendanceResultDto
                {
                    Success = true,
                    VolunteerName = registration.User.FullName,
                    VolunteerImage = registration.User.ProfileImage,
                    VolunteerId = registration.User.Id,
                    PointsAdded = registration.Campaign.PointsReward,
                    TotalPoints = registration.User.Points,
                    Message = "Điểm danh thành công!",
                    AttendanceTime = registration.AttendanceTime.Value
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"   Stack: {ex.StackTrace}");
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}