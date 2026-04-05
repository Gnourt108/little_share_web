namespace little_share_fe.DTOs.CampaignDtos
{
    public class CampaignRegistrationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CampaignId { get; set; }
        public string RoleName { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Shift { get; set; }
        public string Status { get; set; }
        public string QRCode { get; set; }
        public string Notes { get; set; }
        public DateTime RegisteredAt { get; set; }
        public CampaignBasicDto Campaign { get; set; }
    }

    public class CampaignBasicDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public string Location { get; set; }
        public string DetailedLocation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxVolunteers { get; set; }
        public int CurrentVolunteers { get; set; }
        public int PointsReward { get; set; }
        public string Status { get; set; }
        public bool IsUrgent { get; set; }
        public string Requirements { get; set; }
        public string NeededItems { get; set; }
        public string ContactInfo { get; set; }
        public int OrganizationId { get; set; }
        public string SponsorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}