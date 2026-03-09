using AuthApi.DTOs;

namespace AuthApi.Services.Interfaces;

public interface IAuthService
{
    Task Register(RegisterDto dto);
    Task<AuthResponseDto> Login(LoginDto dto);
}