namespace little_share_api.DTOs.CampaignDTO
{
    public class RegistrationDetailDto
    {
        public int Id { get; set; }
        public string VolunteerName { get; set; }
        public string RoleName { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Shift { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsAttended { get; set; }
        public DateTime? AttendanceTime { get; set; }
        public string QRCode { get; set; }
    }
}
