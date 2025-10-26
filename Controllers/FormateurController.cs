using csWorkshop4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace csWorkshop4.Controllers
{
    public class FormateurController : Controller
    {
        private readonly ApplicationContext context;

        public FormateurController(ApplicationContext context)
        {
            this.context = context;
        }

        // GET: Formateur
        public IActionResult Index()
        {
            return View(context.Formateurs.ToList());
        }

        // GET: Formateur/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Formateur/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Formateur formateur)
        {
            if (ModelState.IsValid)
            {
                context.Formateurs.Add(formateur);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(formateur);
        }

        // GET: Formateur/Edit/5
        public IActionResult Edit(int id)
        {
            var formateur = context.Formateurs.Find(id);
            if (formateur == null) return NotFound();
            return View(formateur);
        }

        // POST: Formateur/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Formateur formateur)
        {
            if (id != formateur.ID) return NotFound();

            if (ModelState.IsValid)
            {
                context.Update(formateur);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(formateur);
        }

        // GET: Formateur/Details/5
        public IActionResult Details(int id)
        {
            var formateur = context.Formateurs.FirstOrDefault(f => f.ID == id);
            if (formateur == null) return NotFound();
            return View(formateur);
        }

        // GET: Formateur/Delete/5
        public IActionResult Delete(int id)
        {
            var formateur = context.Formateurs.Find(id);
            if (formateur == null) return NotFound();
            return View(formateur);
        }

        // POST: Formateur/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var formateur = context.Formateurs.Find(id);
            if (formateur != null)
            {
                context.Formateurs.Remove(formateur);
                context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
