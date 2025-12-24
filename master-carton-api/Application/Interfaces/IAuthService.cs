using master_carton_api.Application.DTOs.Auth;
using Microsoft.AspNetCore.Identity.Data;

namespace master_carton_api.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
    }
}
