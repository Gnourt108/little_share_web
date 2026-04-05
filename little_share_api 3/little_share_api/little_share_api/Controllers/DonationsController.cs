using little_share_api.DTOs.DonationDTO;
using little_share_api.Services.DonationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace little_share_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonationsController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationsController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> CreateDonation([FromBody] CreateDonationDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var donation = await _donationService.CreateDonation(userId, dto);
            return Ok(donation);
        }

        [Authorize(Roles = "Organization")]
        [HttpGet]
        public async Task<IActionResult> GetAllDonations([FromQuery] int? organizationId = null)
        {
            var donations = await _donationService.GetAllDonations(organizationId);
            return Ok(donations);
        }

        [Authorize(Roles = "User")]
        [HttpGet("my-donations")]
        public async Task<IActionResult> GetMyDonations()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var donations = await _donationService.GetUserDonations(userId);
            return Ok(donations);
        }

        [Authorize(Roles = "Organization")]
        [HttpPost("confirm/{donationId}")]
        public async Task<IActionResult> ConfirmDonation(int donationId)
        {
            var result = await _donationService.ConfirmDonation(donationId);
            if (!result)
                return NotFound();
            return Ok(new { message = "Donation confirmed" });
        }
    }
}
