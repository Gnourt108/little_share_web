namespace little_share_api.Models
{
    public class CampaignRole
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int MaxCount { get; set; }
        public int CurrentCount { get; set; } = 0;
    }
}
