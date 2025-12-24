namespace master_carton_api.Application.Interfaces
{
    public interface IUserWSClient
    {
        Task<bool> ValidateUserAsync(string username, string password);
    }
}
