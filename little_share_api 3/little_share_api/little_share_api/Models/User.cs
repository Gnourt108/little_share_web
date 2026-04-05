namespace little_share_api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; } // "User" or "Organization"
        public int Points { get; set; } = 0;
        public int CampaignsJoined { get; set; } = 0;
        public int DonationsCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ProfileImage { get; set; }

        // Navigation
        public ICollection<CampaignRegistration> CampaignRegistrations { get; set; }
        public ICollection<Donation> Donations { get; set; }
        public ICollection<RewardExchange> RewardExchanges { get; set; }
    }
}
