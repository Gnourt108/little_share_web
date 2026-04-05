namespace little_share_api.DTOs.ReportDTO
{
    public class CreateReportDto
    {
        public int CampaignId { get; set; }
        public string CampaignName { get; set; }
        public string CampaignCategory { get; set; }
        public decimal TotalExpense { get; set; }
        public int VolunteersCount { get; set; }
        public int AveragePoints { get; set; }
        public string Description { get; set; }
        public DateTime CampaignStartDate { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public string? BannerImage { get; set; }
        public List<ReportExpenseDto> Expenses { get; set; }
    }
}
