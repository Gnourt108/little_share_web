using little_share_api.DTOs.RewardDTO;
using little_share_api.Models;

namespace little_share_api.Service.RewardService
{
    public interface IRewardService
    {
        Task<List<RewardDto>> GetAllRewards();
        Task<RewardDto> GetRewardById(int id);
        Task<RewardDto> CreateReward(int organizationId, CreateRewardDto dto);
        Task<RewardDto> UpdateReward(int rewardId, UpdateRewardDto dto);
        Task<RewardExchange> ExchangeReward(int userId, int rewardId);
        Task<List<RewardExchangeDto>> GetRewardExchanges(int? organizationId = null);
        Task<bool> ConfirmRewardCollection(string qrCode);
        Task<RewardExchangeDto> GetRewardExchangeByQRCode(string qrCode);
        Task<bool> DeleteReward(int rewardId);
        Task<List<RewardDto>> GetRewardsByOrganization(int organizationId);
        Task<bool> ApproveRewardExchange(int exchangeId);
        Task<bool> RejectRewardExchange(int exchangeId, string reason = null);
    }
}