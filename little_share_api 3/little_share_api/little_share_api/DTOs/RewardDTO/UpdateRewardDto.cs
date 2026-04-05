namespace little_share_api.DTOs.RewardDTO
{
    public class UpdateRewardDto
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int PointsCost { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingQuantity { get; set; }
        public string ImageUrl { get; set; }
        public string PickupLocation { get; set; }
    }
}