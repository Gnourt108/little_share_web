namespace little_share_api.Models
{
    public class RewardExchange
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int RewardId { get; set; }
        public Reward Reward { get; set; }
        public int PointsUsed { get; set; }
        public string QRCode { get; set; }
        public string Status { get; set; } // Pending, Collected
        public DateTime ExchangedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CollectedAt { get; set; }
    }
}
