namespace little_share_api.DTOs.CampaignDTO
{
    public class RegistrationByQRDto
    {
        public int Id { get; set; }
        public string VolunteerName { get; set; }
        public string VolunteerImage { get; set; }
        public int VolunteerId { get; set; }
        public string CampaignTitle { get; set; }
        public int CampaignId { get; set; }
        public string RoleName { get; set; }
        public string Shift { get; set; }
        public DateTime SelectedDate { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public bool IsAttended { get; set; }
        public DateTime? AttendanceTime { get; set; }
    }
}
