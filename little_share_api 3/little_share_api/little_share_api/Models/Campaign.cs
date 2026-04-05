namespace little_share_api.Models
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; } // Education, Cooking, Environment, Health, Emergency
        public string ImageUrl { get; set; }
        public string Location { get; set; }
        public string DetailedLocation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxVolunteers { get; set; }
        public int CurrentVolunteers { get; set; } = 0;
        public int PointsReward { get; set; }
        public string Status { get; set; } // Upcoming, Ongoing, Completed
        public bool IsUrgent { get; set; } = false;
        public string Requirements { get; set; }
        public string NeededItems { get; set; }
        public string ContactInfo { get; set; }
        public int OrganizationId { get; set; }
        public User Organization { get; set; }
        public string? SponsorName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<CampaignRole> CampaignRoles { get; set; }
        public ICollection<CampaignRegistration> Registrations { get; set; }
    }
}
