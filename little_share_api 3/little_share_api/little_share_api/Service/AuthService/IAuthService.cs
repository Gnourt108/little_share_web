using little_share_api.DTOs.AuthDTO;

namespace little_share_api.Service.AuthService
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto dto);
        Task<AuthResponseDto> Login(LoginDto dto);
    }
}
