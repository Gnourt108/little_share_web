namespace little_share_fe.DTOs.CampaignDtos
{
    public class ScheduleItemDto
    {
        public int Id { get; set; }
        public string CampaignTitle { get; set; }
        public string RoleName { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Shift { get; set; }
        public string Status { get; set; }
        public string QRCode { get; set; }
        public int PointsReward { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
        public DateTime RegisteredAt { get; set; }
    }
}