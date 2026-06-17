using amine_saoudi.Models;

namespace amine_saoudi.DAO
{
    public interface ICompte
    {
        // Client operations
        void AddClient(Client client);
        IEnumerable<Client> AllClient();

        // Compte operations
        void AddCompte(Compte compte, int clientId);
        Compte? FindCompte(int id);
        IEnumerable<Compte> FindCompte4Client(int idClient);
    }
}
