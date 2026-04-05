namespace little_share_api.DTOs.RewardDTO
{
    public class RewardExchangeDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string RewardName { get; set; }
        public int PointsUsed { get; set; }
        public string QRCode { get; set; }
        public string Status { get; set; }
        public DateTime ExchangedAt { get; set; }
    }
}
