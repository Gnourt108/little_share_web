namespace little_share_fe.DTOs.AuthDtos
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int Points { get; set; }
    }
}
