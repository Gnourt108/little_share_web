namespace little_share_api.Models
{
    public class Report
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public string CampaignCategory { get; set; }
        public decimal TotalExpense { get; set; }
        public int VolunteersCount { get; set; }
        public int AveragePoints { get; set; }
        public string Description { get; set; }
        public DateTime CampaignStartDate { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public string? BannerImage { get; set; }

        // Navigation
        public ICollection<ReportExpense> Expenses { get; set; }
        public ICollection<ReportImage> Images { get; set; }
    }
}
