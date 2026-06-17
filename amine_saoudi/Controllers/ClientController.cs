using amine_saoudi.DAL;
using amine_saoudi.Models;
using Microsoft.AspNetCore.Mvc;

namespace amine_saoudi.Controllers
{
    public class ClientController : Controller
    {
        private readonly ICompte _dao;

        public ClientController(ICompte dao)
        {
            _dao = dao;
        }

        // GET: /Client/Index
        public IActionResult Index()
        {
            var clients = _dao.AllClient();
            return View(clients);
        }

        // GET: /Client/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Client/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _dao.AddClient(client);
                TempData["Success"] = "Client ajouté avec succès !";
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }
    }
}
