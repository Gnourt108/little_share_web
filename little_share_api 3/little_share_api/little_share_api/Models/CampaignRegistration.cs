namespace little_share_api.Models
{
    public class CampaignRegistration
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; }
        public string RoleName { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Shift { get; set; } // e.g., "12:00-18:00"
        public string Notes { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public string QRCode { get; set; }
        public bool IsAttended { get; set; } = false;
        public DateTime? AttendanceTime { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
