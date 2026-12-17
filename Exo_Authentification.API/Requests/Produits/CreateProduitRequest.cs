namespace Exo_Authentification.API.Requests.Produits
{
    public record CreateProduitRequest(string name, string type, decimal price)
    {
    }
}
