using little_share_api.Data;
using little_share_api.DTOs.RewardDTO;
using little_share_api.Models;
using little_share_api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace little_share_api.Service.RewardService
{
    public class RewardService : IRewardService
    {
        private readonly AppDbContext _context;

        public RewardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RewardDto>> GetAllRewards()
        {
            var rewards = await _context.Rewards
                .Where(r => r.RemainingQuantity > 0)
                .ToListAsync();

            return rewards.Select(r => new RewardDto
            {
                Id = r.Id,
                Name = r.Name,
                Category = r.Category,
                PointsCost = r.PointsCost,
                TotalQuantity = r.TotalQuantity,
                RemainingQuantity = r.RemainingQuantity,
                ImageUrl = r.ImageUrl,
                PickupLocation = r.PickupLocation
            }).ToList();
        }

        public async Task<RewardDto> GetRewardById(int id)
        {
            var reward = await _context.Rewards.FindAsync(id);
            if (reward == null) return null;

            return new RewardDto
            {
                Id = reward.Id,
                Name = reward.Name,
                Category = reward.Category,
                PointsCost = reward.PointsCost,
                TotalQuantity = reward.TotalQuantity,
                RemainingQuantity = reward.RemainingQuantity,
                ImageUrl = reward.ImageUrl,
                PickupLocation = reward.PickupLocation
            };
        }

        public async Task<RewardDto> CreateReward(int organizationId, CreateRewardDto dto)
        {
            var reward = new Reward
            {
                Name = dto.Name,
                Category = dto.Category,
                PointsCost = dto.PointsCost,
                TotalQuantity = dto.TotalQuantity,
                RemainingQuantity = dto.TotalQuantity,
                ImageUrl = dto.ImageUrl,
                PickupLocation = dto.PickupLocation,
                OrganizationId = organizationId
            };

            _context.Rewards.Add(reward);
            await _context.SaveChangesAsync();

            return await GetRewardById(reward.Id);
        }

        public async Task<RewardDto> UpdateReward(int rewardId, UpdateRewardDto dto)
        {
            var reward = await _context.Rewards.FindAsync(rewardId);
            if (reward == null) return null;

            reward.Name = dto.Name;
            reward.Category = dto.Category;
            reward.PointsCost = dto.PointsCost;
            reward.TotalQuantity = dto.TotalQuantity;
            reward.RemainingQuantity = dto.RemainingQuantity;
            reward.ImageUrl = dto.ImageUrl;
            reward.PickupLocation = dto.PickupLocation;

            await _context.SaveChangesAsync();

            return await GetRewardById(reward.Id);
        }

        public async Task<RewardExchange> ExchangeReward(int userId, int rewardId)
        {
            var user = await _context.Users.FindAsync(userId);
            var reward = await _context.Rewards.FindAsync(rewardId);

            if (user == null || reward == null)
                throw new Exception("User or Reward not found");

            if (user.Points < reward.PointsCost)
                throw new Exception("Insufficient points");

            if (reward.RemainingQuantity <= 0)
                throw new Exception("Reward out of stock");

            var qrCode = $"REWARD-{rewardId}-USER-{userId}-{Guid.NewGuid().ToString().Substring(0, 8)}";
            
            // Tạo URL công khai cho QR code reward
            var qrUrl = NetworkHelper.GetPublicUrl($"/Public/ConfirmReward?QRCode={qrCode}");

            // Create exchange with Pending status - DON'T deduct points or quantity yet
            var exchange = new RewardExchange
            {
                UserId = userId,
                RewardId = rewardId,
                PointsUsed = reward.PointsCost,
                QRCode = qrUrl, // Lưu URL đầy đủ thay vì chỉ mã
                Status = "Pending"  // Waiting for organization approval
            };

            _context.RewardExchanges.Add(exchange);
            await _context.SaveChangesAsync();

            // Create notification for user
            var notification = new Notification
            {
                UserId = userId,
                Title = "Yêu cầu đổi quà đã được gửi",
                Message = $"Yêu cầu đổi quà '{reward.Name}' đang chờ tổ chức xét duyệt.",
                Type = "RewardPending"
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return exchange;
        }

        public async Task<List<RewardExchangeDto>> GetRewardExchanges(int? organizationId = null)
        {
            var query = _context.RewardExchanges
                .Include(re => re.User)
                .Include(re => re.Reward)
                .AsQueryable();

            if (organizationId.HasValue)
                query = query.Where(re => re.Reward.OrganizationId == organizationId);

            var exchanges = await query.OrderByDescending(e => e.ExchangedAt).ToListAsync();

            return exchanges.Select(e => new RewardExchangeDto
            {
                Id = e.Id,
                UserName = e.User.FullName,
                RewardName = e.Reward.Name,
                PointsUsed = e.PointsUsed,
                QRCode = e.QRCode,
                Status = e.Status,
                ExchangedAt = e.ExchangedAt
            }).ToList();
        }

        public async Task<bool> ApproveRewardExchange(int exchangeId)
        {
            var exchange = await _context.RewardExchanges
                .Include(e => e.User)
                .Include(e => e.Reward)
                .FirstOrDefaultAsync(e => e.Id == exchangeId);

            if (exchange == null || exchange.Status != "Pending")
                return false;

            // Check if user still has enough points
            if (exchange.User.Points < exchange.PointsUsed)
                throw new Exception("User no longer has enough points");

            // Check if reward still available
            if (exchange.Reward.RemainingQuantity <= 0)
                throw new Exception("Reward is out of stock");

            // NOW deduct points and quantity
            exchange.User.Points -= exchange.PointsUsed;
            exchange.Reward.RemainingQuantity--;
            exchange.Status = "Approved";

            // Create notification for user
            var notification = new Notification
            {
                UserId = exchange.UserId,
                Title = "Yêu cầu đổi quà được chấp nhận",
                Message = $"Yêu cầu đổi quà '{exchange.Reward.Name}' đã được phê duyệt! Vui lòng đến {exchange.Reward.PickupLocation} để nhận quà.",
                Type = "RewardApproved"
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectRewardExchange(int exchangeId, string reason = null)
        {
            var exchange = await _context.RewardExchanges
                .Include(e => e.User)
                .Include(e => e.Reward)
                .FirstOrDefaultAsync(e => e.Id == exchangeId);

            if (exchange == null || exchange.Status != "Pending")
                return false;

            exchange.Status = "Rejected";

            // Create notification for user
            var message = $"Yêu cầu đổi quà '{exchange.Reward.Name}' đã bị từ chối.";
            if (!string.IsNullOrEmpty(reason))
                message += $" Lý do: {reason}";

            var notification = new Notification
            {
                UserId = exchange.UserId,
                Title = "Yêu cầu đổi quà bị từ chối",
                Message = message,
                Type = "RewardRejected"
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RewardExchangeDto> GetRewardExchangeByQRCode(string qrCode)
        {
            var exchange = await _context.RewardExchanges
                .Include(e => e.User)
                .Include(e => e.Reward)
                .FirstOrDefaultAsync(e => e.QRCode.Contains(qrCode)); // Tìm theo mã QR gốc trong URL

            if (exchange == null)
                return null;

            return new RewardExchangeDto
            {
                Id = exchange.Id,
                UserName = exchange.User.FullName,
                RewardName = exchange.Reward.Name,
                PointsUsed = exchange.PointsUsed,
                QRCode = exchange.QRCode,
                Status = exchange.Status,
                ExchangedAt = exchange.ExchangedAt
            };
        }

        public async Task<bool> ConfirmRewardCollection(string qrCode)
        {
            var exchange = await _context.RewardExchanges
                .Include(e => e.User)
                .Include(e => e.Reward)
                .FirstOrDefaultAsync(e => e.QRCode.Contains(qrCode)); // Tìm theo mã QR gốc trong URL

            if (exchange == null || exchange.Status != "Approved")
                return false;

            exchange.Status = "Collected";
            exchange.CollectedAt = DateTime.UtcNow;

            // Create notification for user
            var notification = new Notification
            {
                UserId = exchange.UserId,
                Title = "Đã nhận quà thành công",
                Message = $"Bạn đã nhận quà '{exchange.Reward.Name}' thành công!",
                Type = "RewardCollected"
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteReward(int rewardId)
        {
            var reward = await _context.Rewards.FindAsync(rewardId);
            if (reward == null) return false;

            // Check if reward has pending or approved exchanges
            var hasActiveExchanges = await _context.RewardExchanges
                .AnyAsync(re => re.RewardId == rewardId &&
                    (re.Status == "Pending" || re.Status == "Approved"));

            if (hasActiveExchanges)
                throw new Exception("Cannot delete reward with pending or approved exchanges");

            _context.Rewards.Remove(reward);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<RewardDto>> GetRewardsByOrganization(int organizationId)
        {
            var rewards = await _context.Rewards
                .Where(r => r.OrganizationId == organizationId)
                .ToListAsync();

            return rewards.Select(r => new RewardDto
            {
                Id = r.Id,
                Name = r.Name,
                Category = r.Category,
                PointsCost = r.PointsCost,
                TotalQuantity = r.TotalQuantity,
                RemainingQuantity = r.RemainingQuantity,
                ImageUrl = r.ImageUrl,
                PickupLocation = r.PickupLocation
            }).ToList();
        }

        
    }
}