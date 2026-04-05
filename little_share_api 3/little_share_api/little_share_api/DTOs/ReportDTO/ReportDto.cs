namespace little_share_api.DTOs.ReportDTO
{
    public class ReportDto
    {
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public DateTime ExpenseDate { get; set; }
    }
}
