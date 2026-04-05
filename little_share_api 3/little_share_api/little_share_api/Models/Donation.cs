namespace little_share_api.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string DonationType { get; set; } // Books, Clothes, Toys, Cash
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Condition { get; set; } // New, Good, Fair, OK
        public string Notes { get; set; }
        public int EstimatedPoints { get; set; }
        public int? SelectedOrganizationId { get; set; }
        public string Status { get; set; } // Pending, Confirme
        public DateTime DonatedAt { get; set; } = DateTime.UtcNow;
    }
}
