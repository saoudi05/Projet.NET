using amine_saoudi.Data;
using amine_saoudi.Models;
using Microsoft.EntityFrameworkCore;

namespace amine_saoudi.DAO
{
    public class CompteDao : ICompte
    {
        private readonly AppDbContext _context;

        public CompteDao(AppDbContext context)
        {
            _context = context;
        }

        //  Client 

        public void AddClient(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        public IEnumerable<Client> AllClient()
        {
            return _context.Clients.Include(c => c.Comptes).ToList();
        }

        // Compte 

        public void AddCompte(Compte compte, int clientId)
        {
            compte.ClientId = clientId;
            compte.DateCreation = DateTime.Now;
            _context.Comptes.Add(compte);
            _context.SaveChanges();
        }

        public Compte? FindCompte(int id)
        {
            return _context.Comptes.Include(c => c.Client).FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Compte> FindCompte4Client(int idClient)
        {
            return _context.Comptes
                           .Where(c => c.ClientId == idClient)
                           .Include(c => c.Client)
                           .ToList();
        }
    }
}
