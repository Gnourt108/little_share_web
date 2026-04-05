namespace little_share_fe.DTOs.CampaignDtos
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
