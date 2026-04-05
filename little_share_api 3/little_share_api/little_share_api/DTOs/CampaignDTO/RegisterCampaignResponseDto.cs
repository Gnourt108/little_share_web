namespace little_share_api.DTOs.CampaignDTO
{
    public class RegisterCampaignResponseDto
    {
        public int RegistrationId { get; set; }
        public string QRCode { get; set; }
        public string QRCodeUrl { get; set; }
        public string CampaignTitle { get; set; }
        public string VolunteerName { get; set; }
        public string Message { get; set; }
    }
}
