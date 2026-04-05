namespace little_share_api.DTOs.CampaignDTO
{
    public class CreateCampaignDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public string Location { get; set; }
        public string DetailedLocation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxVolunteers { get; set; }
        public int PointsReward { get; set; }
        public bool IsUrgent { get; set; }
        public string Requirements { get; set; }
        public string NeededItems { get; set; }
        public string ContactInfo { get; set; }
        public string? SponsorName { get; set; }
    }
}
