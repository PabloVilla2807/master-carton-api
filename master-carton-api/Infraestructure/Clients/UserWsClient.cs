using master_carton_api.Application.Interfaces;

namespace master_carton_api.Infraestructure.Clients
{
    public class UserWsClient : IUserWSClient
    {
        private readonly HttpClient _http;

        public UserWsClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> ValidateUserAsync(string user, string pass)
        {
            var response = await _http.PostAsJsonAsync("/auth/validate", new { user, pass });

            return response.IsSuccessStatusCode;
        }
    }
}
