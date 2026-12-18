namespace Exo_Authentification.API.Requests.Users
{
    public record CreateUserRequest(string userName, string email, string password)
    {
    }
}
