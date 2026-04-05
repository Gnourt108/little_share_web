namespace little_share_api.DTOs.CampaignDTO
{
    public class CampaignRoleDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int MaxCount { get; set; }
        public int CurrentCount { get; set; }
    }
}
