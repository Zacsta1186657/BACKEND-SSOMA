using SSOMA.Application.DTOs;

namespace SSOMA.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
}
