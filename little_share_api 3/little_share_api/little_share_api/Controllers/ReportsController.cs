using little_share_api.Data;
using little_share_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Organization")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/reports
        [HttpGet]
        public async Task<IActionResult> GetReports()
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var reports = await _context.Reports
                .Include(r => r.Expenses)
                .Include(r => r.Images)
                .Where(r => _context.Campaigns
                    .Any(c => c.Id == r.CampaignId && c.OrganizationId == organizationId))
                .OrderByDescending(r => r.LastUpdated)
                .Select(r => new
                {
                    r.Id,
                    r.CampaignName,
                    r.CampaignCategory,
                    r.TotalExpense,
                    r.VolunteersCount,
                    r.AveragePoints,
                    r.LastUpdated,
                    ExpensesCount = r.Expenses.Count,
                    ImagesCount = r.Images.Count
                })
                .ToListAsync();

            return Ok(reports);
        }

        // GET: api/reports/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportDetail(int id)
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var report = await _context.Reports
                .Include(r => r.Expenses)
                .Include(r => r.Images)
                .Where(r => r.Id == id &&
                       _context.Campaigns.Any(c => c.Id == r.CampaignId && c.OrganizationId == organizationId))
                .FirstOrDefaultAsync();

            if (report == null)
                return NotFound(new { message = "Không tìm thấy báo cáo" });

            return Ok(report);
        }

        // POST: api/reports
        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportDto dto)
        {
            try
            {
                var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                // Kiểm tra campaign có thuộc organization không
                var campaign = await _context.Campaigns
                    .FirstOrDefaultAsync(c => c.Id == dto.CampaignId && c.OrganizationId == organizationId);

                if (campaign == null)
                    return BadRequest(new { message = "Chiến dịch không tồn tại hoặc không thuộc quyền quản lý" });

                var report = new Report
                {
                    CampaignId = dto.CampaignId,
                    CampaignName = campaign.Title,
                    CampaignCategory = campaign.Category,
                    TotalExpense = dto.TotalExpense,
                    VolunteersCount = dto.VolunteersCount,
                    AveragePoints = dto.AveragePoints,
                    Description = dto.Description,
                    CampaignStartDate = campaign.StartDate,
                    CampaignEndDate = campaign.EndDate,
                    BannerImage = campaign.ImageUrl,
                    LastUpdated = DateTime.UtcNow
                };

                _context.Reports.Add(report);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Tạo báo cáo thành công", reportId = report.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/reports/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var report = await _context.Reports
                .Include(r => r.Expenses)
                .Include(r => r.Images)
                .Where(r => r.Id == id &&
                       _context.Campaigns.Any(c => c.Id == r.CampaignId && c.OrganizationId == organizationId))
                .FirstOrDefaultAsync();

            if (report == null)
                return NotFound(new { message = "Không tìm thấy báo cáo" });

            // Xóa expenses và images liên quan
            _context.ReportExpenses.RemoveRange(report.Expenses);
            _context.ReportImages.RemoveRange(report.Images);
            _context.Reports.Remove(report);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa báo cáo thành công" });
        }
    }

    public class CreateReportDto
    {
        public int CampaignId { get; set; }
        public decimal TotalExpense { get; set; }
        public int VolunteersCount { get; set; }
        public int AveragePoints { get; set; }
        public string Description { get; set; }
    }
}
