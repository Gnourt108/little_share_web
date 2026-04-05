namespace little_share_api.Models
{
    public class Reward
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int PointsCost { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }
        public string ImageUrl { get; set; }
        public string PickupLocation { get; set; }
        public int OrganizationId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ⭐ Navigation properties
        public ICollection<RewardExchange> RewardExchanges { get; set; }
    }
}
