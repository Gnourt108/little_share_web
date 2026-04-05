namespace little_share_api.DTOs.CampaignDTO
{
    public class AttendanceResultDto
    {
        public bool Success { get; set; }
        public string VolunteerName { get; set; }
        public string? VolunteerImage { get; set; }
        public int VolunteerId { get; set; }
        public int PointsAdded { get; set; }
        public int TotalPoints { get; set; }
        public string Message { get; set; }
        public DateTime AttendanceTime { get; set; }
    }
}
