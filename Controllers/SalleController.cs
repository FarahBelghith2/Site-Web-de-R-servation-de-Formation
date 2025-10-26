using csWorkshop4.DataAccess;
using csWorkshop4.Models;
using Microsoft.AspNetCore.Mvc;

namespace csWorkshop4.Controllers
{
    public class SalleController : Controller
    {
        private readonly SalleDAO salleDAO;

        public SalleController(SalleDAO salleDAO)
        {
            this.salleDAO = salleDAO;
        }

        public IActionResult Index()
        {
            return View(salleDAO.GetAll());
        }

        public IActionResult Details(int id)
        {
            var salle = salleDAO.GetById(id);
            if (salle == null)
                return NotFound();
            return View(salle);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Salle salle)
        {
            if (ModelState.IsValid)
            {
                salleDAO.Add(salle);
                return RedirectToAction(nameof(Index));
            }
            return View(salle);
        }

        public IActionResult Edit(int id)
        {
            var salle = salleDAO.GetById(id);
            if (salle == null)
                return NotFound();
            return View(salle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Salle salle)
        {
            if (id != salle.ID)
                return NotFound();

            if (ModelState.IsValid)
            {
                salleDAO.Update(salle);
                return RedirectToAction(nameof(Index));
            }
            return View(salle);
        }

        public IActionResult Delete(int id)
        {
            var salle = salleDAO.GetById(id);
            if (salle == null)
                return NotFound();
            return View(salle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            salleDAO.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
