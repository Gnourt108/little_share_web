namespace little_share_api.DTOs.CampaignDTO
{
    public class RegisterCampaignDto
    {
        public int CampaignId { get; set; }
        public string RoleName { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Shift { get; set; }
        public string Notes { get; set; }
    }
}
