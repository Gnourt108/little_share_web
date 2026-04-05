namespace little_share_fe.DTOs.UserDtos
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int Points { get; set; }
        public int CampaignsJoined { get; set; }
        public int DonationsCount { get; set; }
        public string? ProfileImage { get; set; }
    }
}
