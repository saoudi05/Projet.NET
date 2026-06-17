using amine_saoudi.DAL;
using amine_saoudi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace amine_saoudi.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompte _dao;

        public CompteController(ICompte dao)
        {
            _dao = dao;
        }

        // GET: /Compte/Create
        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_dao.AllClient(), "Id", "Nom");
            return View();
        }

        // POST: /Compte/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Compte compte, int clientId)
        {
            if (ModelState.IsValid)
            {
                _dao.AddCompte(compte, clientId);
                TempData["Success"] = "Compte ajouté avec succès !";
                return RedirectToAction("Index", "Client");
            }
            ViewBag.Clients = new SelectList(_dao.AllClient(), "Id", "Nom");
            return View(compte);
        }

        // GET: /Compte/Solde?id=1
        public IActionResult Solde(int id)
        {
            var compte = _dao.FindCompte(id);
            if (compte == null)
            {
                TempData["Error"] = "Compte introuvable.";
                return RedirectToAction("Index", "Client");
            }
            return View(compte);
        }

        // GET: /Compte/ParClient?idClient=1
        public IActionResult ParClient(int idClient)
        {
            var comptes = _dao.FindCompte4Client(idClient);
            ViewBag.IdClient = idClient;
            return View(comptes);
        }
    }
}
