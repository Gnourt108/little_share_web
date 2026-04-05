using little_share_api.Data;
using little_share_api.DTOs.DonationDTO;
using little_share_api.Models;
using little_share_api.Services.DonationServices;
using Microsoft.EntityFrameworkCore;

namespace little_share_api.Services.DonationService
{
    public class DonationService : IDonationService
    {
        private readonly AppDbContext _context;

        public DonationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Donation> CreateDonation(int userId, CreateDonationDto dto)
        {
            // Calculate points based on quantity and condition
            int basePoints = dto.Quantity * 10;
            int conditionMultiplier = dto.Condition switch
            {
                "Mới" => 3,
                "Tốt" => 2,
                "Khá" => 1,
                _ => 1
            };

            var donation = new Donation
            {
                UserId = userId,
                DonationType = dto.DonationType,
                Category = dto.Category,
                Quantity = dto.Quantity,
                Condition = dto.Condition,
                Notes = dto.Notes,
                SelectedOrganizationId = dto.SelectedOrganizationId,
                EstimatedPoints = basePoints * conditionMultiplier,
                Status = "Pending"
            };

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            return donation;
        }

        public async Task<List<DonationDto>> GetAllDonations(int? organizationId = null)
        {
            var query = _context.Donations
                .Include(d => d.User)
                .AsQueryable();

            if (organizationId.HasValue)
                query = query.Where(d => d.SelectedOrganizationId == organizationId);

            var donations = await query.ToListAsync();

            return donations.Select(d => new DonationDto
            {
                Id = d.Id,
                UserName = d.User.FullName,
                DonationType = d.DonationType,
                Category = d.Category,
                Quantity = d.Quantity,
                Condition = d.Condition,
                EstimatedPoints = d.EstimatedPoints,
                Status = d.Status,
                DonatedAt = d.DonatedAt
            }).ToList();
        }

        public async Task<List<Donation>> GetUserDonations(int userId)
        {
            return await _context.Donations
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonatedAt)
                .ToListAsync();
        }

        public async Task<bool> ConfirmDonation(int donationId)
        {
            var donation = await _context.Donations
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == donationId);

            if (donation == null) return false;

            donation.Status = "Confirmed";
            donation.User.Points += donation.EstimatedPoints;
            donation.User.DonationsCount++;

            var notification = new Notification
            {
                UserId = donation.UserId,
                Title = "Quyên góp được xác nhận",
                Message = $"Quyên góp của bạn đã được xác nhận. Bạn nhận được {donation.EstimatedPoints} điểm!",
                Type = "Approved"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
