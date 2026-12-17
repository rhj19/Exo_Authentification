namespace Exo_Authentification.API.Requests.Users
{
    public record UpdateUserRequest(string userName, string password, string email)
    {
    }
}
