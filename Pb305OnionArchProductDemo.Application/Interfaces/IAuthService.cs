using Pb305OnionArchProductDemo.Application.Dtos;

namespace Pb305OnionArchProductDemo.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<bool> UserExists(string email);
}