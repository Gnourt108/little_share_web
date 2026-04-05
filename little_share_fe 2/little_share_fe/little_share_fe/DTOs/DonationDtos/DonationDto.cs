namespace little_share_fe.DTOs.DonationDtos
{
    public class DonationDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string DonationType { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Condition { get; set; }
        public int EstimatedPoints { get; set; }
        public string Status { get; set; }
        public DateTime DonatedAt { get; set; }
    }
}
