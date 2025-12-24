namespace master_carton_api.Application.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
    }
}
