using little_share_api.Models;
using little_share_api.DTOs.DonationDTO;

namespace little_share_api.Services.DonationServices
{
    public interface IDonationService
    {
        Task<Donation> CreateDonation(int userId, CreateDonationDto dto);
        Task<List<DonationDto>> GetAllDonations(int? organizationId = null);
        Task<List<Donation>> GetUserDonations(int userId);
        Task<bool> ConfirmDonation(int donationId);
    }
}
