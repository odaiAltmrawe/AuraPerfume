using AuraPerfume.Services.AuthService.DTOs;

namespace AuraPerfume.Services.AuthService
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto model);
        Task<AuthResponseDto?> LoginAsync(LoginDto model);
    }
}