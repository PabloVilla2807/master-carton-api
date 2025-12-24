using master_carton_api.Application.DTOs.Auth;
using master_carton_api.Application.Interfaces;

namespace master_carton_api.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserWSClient _userWsClient;
        private readonly IJwtService _jwtService;

        public AuthService(IUserWSClient userWsClient, IJwtService jwtService)
        {
            _userWsClient = userWsClient;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var isValid = await _userWsClient.ValidateUserAsync(
                dto.Username, dto.Password);

            if (!isValid)
                return null;

            var expiresAt = DateTime.UtcNow.AddMinutes(30);

            var token = _jwtService.GenerateToken(dto.Username);

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt
            };
        }
    }
}
