using little_share_api.Data;
using little_share_api.DTOs.CampaignDTO;
using little_share_api.Models;
using little_share_api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace little_share_api.Service.CampaignService
{
    public class CampaignService : ICampaignService
    {
        private readonly AppDbContext _context;

        public CampaignService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CampaignDetailDto>> GetAllCampaigns(string? category = null, string? search = null)
        {
            var query = _context.Campaigns
                .Include(c => c.Organization)
                .Include(c => c.CampaignRoles)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "Tất cả")
                query = query.Where(c => c.Category == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Title.Contains(search) || c.Description.Contains(search));

            var campaigns = await query.ToListAsync();

            return campaigns.Select(c => new CampaignDetailDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Category = c.Category,
                ImageUrl = c.ImageUrl,
                Location = c.Location,
                DetailedLocation = c.DetailedLocation,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                MaxVolunteers = c.MaxVolunteers,
                CurrentVolunteers = c.CurrentVolunteers,
                PointsReward = c.PointsReward,
                Status = c.Status,
                IsUrgent = c.IsUrgent,
                Requirements = c.Requirements,
                NeededItems = c.NeededItems,
                ContactInfo = c.ContactInfo,
                OrganizationName = c.Organization.FullName,
                OrganizationId = c.OrganizationId,
                SponsorName = c.SponsorName,
                CreatedAt = c.CreatedAt,
                Roles = c.CampaignRoles.Select(r => new CampaignRoleDto
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    MaxCount = r.MaxCount,
                    CurrentCount = r.CurrentCount
                }).ToList()
            }).ToList();
        }

        public async Task<CampaignDetailDto> GetCampaignById(int id)
        {
            var campaign = await _context.Campaigns
                .Include(c => c.Organization)
                .Include(c => c.CampaignRoles)
                .Include(c => c.Registrations)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (campaign == null) return null;

            return new CampaignDetailDto
            {
                Id = campaign.Id,
                Title = campaign.Title,
                Description = campaign.Description,
                Category = campaign.Category,
                ImageUrl = campaign.ImageUrl,
                Location = campaign.Location,
                DetailedLocation = campaign.DetailedLocation,
                StartDate = campaign.StartDate,
                EndDate = campaign.EndDate,
                MaxVolunteers = campaign.MaxVolunteers,
                CurrentVolunteers = campaign.CurrentVolunteers,
                PointsReward = campaign.PointsReward,
                Status = campaign.Status,
                IsUrgent = campaign.IsUrgent,
                Requirements = campaign.Requirements,
                NeededItems = campaign.NeededItems,
                ContactInfo = campaign.ContactInfo,
                OrganizationName = campaign.Organization.FullName,
                OrganizationId = campaign.OrganizationId,
                SponsorName = campaign.SponsorName,
                CreatedAt = campaign.CreatedAt,
                PendingApprovals = campaign.Registrations.Count(r => r.Status == "Pending"),
                Roles = campaign.CampaignRoles.Select(r => new CampaignRoleDto
                {
                    Id = r.Id,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    MaxCount = r.MaxCount,
                    CurrentCount = r.CurrentCount
                }).ToList()
            };
        }

        public async Task<CampaignDetailDto> CreateCampaign(int organizationId, CreateCampaignDto dto)
        {
            try
            {
                var campaign = new Campaign
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Category = dto.Category,
                    ImageUrl = dto.ImageUrl,
                    Location = dto.Location,
                    DetailedLocation = dto.DetailedLocation,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    MaxVolunteers = dto.MaxVolunteers,
                    PointsReward = dto.PointsReward,
                    IsUrgent = dto.IsUrgent,
                    Requirements = dto.Requirements,
                    NeededItems = dto.NeededItems,
                    ContactInfo = dto.ContactInfo,
                    SponsorName = dto.SponsorName,
                    OrganizationId = organizationId,
                    Status = "Upcoming",
                    CurrentVolunteers = 0,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Campaigns.Add(campaign);
                await _context.SaveChangesAsync();

                return await GetCampaignById(campaign.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating campaign: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task<CampaignDetailDto> UpdateCampaign(int campaignId, int organizationId, CreateCampaignDto dto)
        {
            try
            {
                var campaign = await _context.Campaigns
                    .FirstOrDefaultAsync(c => c.Id == campaignId && c.OrganizationId == organizationId);

                if (campaign == null)
                    return null;

                campaign.Title = dto.Title;
                campaign.Description = dto.Description;
                campaign.Category = dto.Category;
                campaign.ImageUrl = dto.ImageUrl;
                campaign.Location = dto.Location;
                campaign.DetailedLocation = dto.DetailedLocation;
                campaign.StartDate = dto.StartDate;
                campaign.EndDate = dto.EndDate;
                campaign.MaxVolunteers = dto.MaxVolunteers;
                campaign.PointsReward = dto.PointsReward;
                campaign.IsUrgent = dto.IsUrgent;
                campaign.Requirements = dto.Requirements;
                campaign.NeededItems = dto.NeededItems;
                campaign.ContactInfo = dto.ContactInfo;
                campaign.SponsorName = dto.SponsorName;

                await _context.SaveChangesAsync();

                return await GetCampaignById(campaign.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating campaign: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteCampaign(int campaignId, int organizationId)
        {
            try
            {
                var campaign = await _context.Campaigns
                    .Include(c => c.Registrations)
                    .FirstOrDefaultAsync(c => c.Id == campaignId && c.OrganizationId == organizationId);

                if (campaign == null)
                    return false;

                if (campaign.Registrations != null && campaign.Registrations.Any())
                {
                    _context.CampaignRegistrations.RemoveRange(campaign.Registrations);
                    Console.WriteLine($"Deleted {campaign.Registrations.Count} registrations");
                }

                _context.Campaigns.Remove(campaign);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Campaign {campaignId} deleted successfully");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting campaign: {ex.Message}");
                return false;
            }
        }

        public async Task<RegisterCampaignResponseDto> RegisterForCampaign(int userId, RegisterCampaignDto dto)
        {
            var campaign = await _context.Campaigns.FindAsync(dto.CampaignId);
            if (campaign == null || campaign.CurrentVolunteers >= campaign.MaxVolunteers)
                return null;

            // Tạo mã QR ngắn gọn và duy nhất
            var qrCode = $"CAMP-{dto.CampaignId}-USER-{userId}-{DateTime.Now:yyyyMMddHHmmss}";
            
            Console.WriteLine($"🔗 Generated QR Code: {qrCode}");

            var registration = new CampaignRegistration
            {
                UserId = userId,
                CampaignId = dto.CampaignId,
                RoleName = dto.RoleName,
                SelectedDate = dto.SelectedDate,
                Shift = dto.Shift,
                Notes = dto.Notes,
                Status = "Pending",
                QRCode = qrCode,
                RegisteredAt = DateTime.UtcNow
            };

            _context.CampaignRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            // Tạo URL đầy đủ cho QR code
            var frontendPort = 7069; // Port của frontend
            var qrUrl = NetworkHelper.GetPublicUrl($"/Public/ConfirmAttendance?QRCode={qrCode}", frontendPort);
            
            Console.WriteLine($"🔗 Generated QR URL: {qrUrl}");

            return new RegisterCampaignResponseDto
            {
                RegistrationId = registration.Id,
                QRCode = qrCode,
                QRCodeUrl = qrUrl,
                CampaignTitle = campaign.Title,
                VolunteerName = "", // Sẽ được set ở controller
                Message = "Đăng ký thành công! Vui lòng chờ tổ chức phê duyệt."
            };
        }

        public async Task<List<object>> GetUserRegistrations(int userId)
        {
            var registrations = await _context.CampaignRegistrations
                .Include(r => r.Campaign)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.SelectedDate)
                .Select(r => new
                {
                    r.Id,
                    CampaignTitle = r.Campaign.Title,
                    r.RoleName,
                    Date = r.SelectedDate,
                    r.Shift,
                    Points = r.IsAttended ? r.Campaign.PointsReward : 0,
                    r.Status,
                    Location = r.Campaign.Location,
                    r.IsAttended,
                    r.QRCode
                })
                .ToListAsync();

            return registrations.Cast<object>().ToList();
        }

        public async Task<List<RegistrationDetailDto>> GetCampaignRegistrations(int campaignId, string? status = null)
        {
            var query = _context.CampaignRegistrations
                .Include(r => r.User)
                .Where(r => r.CampaignId == campaignId);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.Status.ToLower() == status.ToLower());
            }

            var registrations = await query.ToListAsync();

            return registrations.Select(r => new RegistrationDetailDto
            {
                Id = r.Id,
                VolunteerName = r.User.FullName,
                RoleName = r.RoleName,
                SelectedDate = r.SelectedDate,
                Shift = r.Shift,
                Status = r.Status,
                Notes = r.Notes,
                RegisteredAt = r.RegisteredAt,
                IsAttended = r.IsAttended,
                AttendanceTime = r.AttendanceTime,
                QRCode = r.QRCode
            }).ToList();
        }

        public async Task<RegistrationByQRDto> GetRegistrationByQRCode(string qrCode)
        {
            var registration = await _context.CampaignRegistrations
                .Include(r => r.User)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.QRCode == qrCode);

            if (registration == null)
                return null;

            return new RegistrationByQRDto
            {
                Id = registration.Id,
                VolunteerName = registration.User.FullName,
                VolunteerImage = registration.User.ProfileImage,
                VolunteerId = registration.User.Id,
                CampaignTitle = registration.Campaign.Title,
                CampaignId = registration.CampaignId,
                RoleName = registration.RoleName,
                Shift = registration.Shift,
                SelectedDate = registration.SelectedDate,
                Notes = registration.Notes,
                Status = registration.Status,
                IsAttended = registration.IsAttended,
                AttendanceTime = registration.AttendanceTime
            };
        }

        public async Task<bool> ApproveCampaignRegistration(int registrationId)
        {
            var registration = await _context.CampaignRegistrations
                .Include(r => r.Campaign)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null) return false;

            registration.Status = "Approved";
            registration.Campaign.CurrentVolunteers++;

            var notification = new Notification
            {
                UserId = registration.UserId,
                Title = "Đăng ký được duyệt",
                Message = $"Đăng ký của bạn cho chiến dịch '{registration.Campaign.Title}' đã được phê duyệt!",
                Type = "Approved"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectCampaignRegistration(int registrationId)
        {
            var registration = await _context.CampaignRegistrations
                .Include(r => r.Campaign)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null) return false;

            registration.Status = "Rejected";

            var notification = new Notification
            {
                UserId = registration.UserId,
                Title = "Đăng ký bị từ chối",
                Message = $"Đăng ký của bạn cho chiến dịch '{registration.Campaign.Title}' đã bị từ chối.",
                Type = "Rejected"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AttendanceResultDto> MarkAttendance(int registrationId)
        {
            var registration = await _context.CampaignRegistrations
                .Include(r => r.Campaign)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null || registration.Status != "Approved" || registration.IsAttended)
                return null;

            registration.IsAttended = true;
            registration.AttendanceTime = DateTime.UtcNow;

            // Cộng điểm cho user
            registration.User.Points += registration.Campaign.PointsReward;
            registration.User.CampaignsJoined += 1;

            await _context.SaveChangesAsync();

            return new AttendanceResultDto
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
        }
    }
}