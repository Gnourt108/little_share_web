namespace little_share_fe.DTOs.DonationDtos
{
    public class CreateDonationDto
    {
        public string DonationType { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Condition { get; set; }
        public string Notes { get; set; }
        public int? SelectedOrganizationId { get; set; }
    }
}
