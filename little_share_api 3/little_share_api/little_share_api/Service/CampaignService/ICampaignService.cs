using little_share_api.DTOs.CampaignDTO;

namespace little_share_api.Service.CampaignService
{
    public interface ICampaignService
    {
        Task<List<CampaignDetailDto>> GetAllCampaigns(string? category = null, string? search = null);
        Task<CampaignDetailDto> GetCampaignById(int id);
        Task<CampaignDetailDto> CreateCampaign(int organizationId, CreateCampaignDto dto);
        Task<CampaignDetailDto> UpdateCampaign(int campaignId, int organizationId, CreateCampaignDto dto);
        Task<bool> DeleteCampaign(int campaignId, int organizationId);

        // Updated: Trả về RegisterCampaignResponseDto thay vì bool
        Task<RegisterCampaignResponseDto> RegisterForCampaign(int userId, RegisterCampaignDto dto);

        Task<List<object>> GetUserRegistrations(int userId);
        Task<List<RegistrationDetailDto>> GetCampaignRegistrations(int campaignId, string? status = null);

        // New: Lấy registration theo QR code
        Task<RegistrationByQRDto> GetRegistrationByQRCode(string qrCode);

        Task<bool> ApproveCampaignRegistration(int registrationId);
        Task<bool> RejectCampaignRegistration(int registrationId);

        // New: Mark attendance và trả về kết quả
        Task<AttendanceResultDto> MarkAttendance(int registrationId);
    }
}