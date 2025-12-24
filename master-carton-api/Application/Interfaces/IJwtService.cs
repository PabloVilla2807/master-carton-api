namespace master_carton_api.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string username);
    }

}
