using little_share_api.DTOs.RewardDTO;
using little_share_api.Service.RewardService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RewardsController : ControllerBase
    {
        private readonly IRewardService _rewardService;

        public RewardsController(IRewardService rewardService)
        {
            _rewardService = rewardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRewards()
        {
            var rewards = await _rewardService.GetAllRewards();
            return Ok(rewards);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRewardById(int id)
        {
            var reward = await _rewardService.GetRewardById(id);
            if (reward == null)
                return NotFound();
            return Ok(reward);
        }

        [Authorize(Roles = "Organization")]
        [HttpGet("organization")]
        public async Task<IActionResult> GetRewardsByOrganization()
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var rewards = await _rewardService.GetRewardsByOrganization(organizationId);
            return Ok(rewards);
        }

        [Authorize(Roles = "Organization")]
        [HttpPost]
        public async Task<IActionResult> CreateReward([FromBody] CreateRewardDto dto)
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var reward = await _rewardService.CreateReward(organizationId, dto);
            return CreatedAtAction(nameof(GetRewardById), new { id = reward.Id }, reward);
        }

        [Authorize(Roles = "Organization")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReward(int id, [FromBody] UpdateRewardDto dto)
        {
            try
            {
                var reward = await _rewardService.UpdateReward(id, dto);
                if (reward == null)
                    return NotFound();
                return Ok(reward);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "User")]
        [HttpPost("exchange")]
        public async Task<IActionResult> ExchangeReward([FromBody] ExchangeRewardDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var exchange = await _rewardService.ExchangeReward(userId, dto.RewardId);
                return Ok(exchange);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Organization")]
        [HttpGet("exchanges")]
        public async Task<IActionResult> GetRewardExchanges()
        {
            var organizationId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var exchanges = await _rewardService.GetRewardExchanges(organizationId);
            return Ok(exchanges);
        }

        /// <summary>
        /// Duyệt đơn đổi quà - Status chuyển từ Pending -> Approved
        /// </summary>
        [Authorize(Roles = "Organization")]
        [HttpPost("approve-exchange")]
        public async Task<IActionResult> ApproveExchange([FromBody] ApproveExchangeDto dto)
        {
            try
            {
                var result = await _rewardService.ApproveRewardExchange(dto.ExchangeId);
                if (!result)
                    return NotFound(new { message = "Exchange not found or already processed" });
                return Ok(new { message = "Exchange approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Từ chối đơn đổi quà - Status chuyển từ Pending -> Rejected
        /// </summary>
        [Authorize(Roles = "Organization")]
        [HttpPost("reject-exchange")]
        public async Task<IActionResult> RejectExchange([FromBody] RejectExchangeDto dto)
        {
            try
            {
                var result = await _rewardService.RejectRewardExchange(dto.ExchangeId, dto.Reason);
                if (!result)
                    return NotFound(new { message = "Exchange not found or already processed" });
                return Ok(new { message = "Exchange rejected successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Trao quà cho người dùng - Status chuyển từ Approved -> Collected
        /// </summary>
        [Authorize(Roles = "Organization")]
        [HttpPost("confirm-collection")]
        public async Task<IActionResult> ConfirmCollection([FromBody] ConfirmCollectionDto dto)
        {
            var result = await _rewardService.ConfirmRewardCollection(dto.QRCode);
            if (!result)
                return NotFound(new { message = "Exchange not found or not approved" });
            return Ok(new { message = "Reward collection confirmed successfully" });
        }

        /// <summary>
        /// Public endpoint để xác nhận trao quà bằng QR code
        /// </summary>
        [HttpPost("confirm-collection/{qrCode}")]
        public async Task<IActionResult> ConfirmCollectionByQR(string qrCode)
        {
            var result = await _rewardService.ConfirmRewardCollection(qrCode);
            if (!result)
                return NotFound(new { message = "Exchange not found or not approved" });
            return Ok(new { message = "Reward collection confirmed" });
        }

        [HttpGet("by-qrcode/{qrCode}")]
        public async Task<IActionResult> GetRewardByQRCode(string qrCode)
        {
            try
            {
                var exchange = await _rewardService.GetRewardExchangeByQRCode(qrCode);
                if (exchange == null)
                    return NotFound(new { message = "Reward exchange not found" });
                return Ok(exchange);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Organization")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReward(int id)
        {
            try
            {
                var result = await _rewardService.DeleteReward(id);
                if (!result)
                    return NotFound();
                return Ok(new { message = "Reward deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class ConfirmCollectionDto
    {
        public string QRCode { get; set; }
    }
}