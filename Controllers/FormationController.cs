using csWorkshop4.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace csWorkshop4.Controllers
{
    public class FormationController : Controller
    {
        private readonly ApplicationContext context;

        public FormationController(ApplicationContext context)
        {
            this.context = context;
        }

        // GET: FormationController
        public ActionResult Index()
        {
            var formations = context.Formations
                .Include(f => f.Formateur)
                .Include(f => f.Salle)
                .ToList();

            return View(formations);
        }

        // GET: FormationController/Details/5
        public ActionResult Details(int id)
        {
            var formation = context.Formations
                .Include(f => f.Formateur)
                .Include(f => f.Salle)
                .FirstOrDefault(f => f.ID == id);

            if (formation == null) return NotFound();
            return View(formation);
        }

        // GET: FormationController/Create
        public ActionResult Create()
        {
            ViewBag.FormateurID = new SelectList(context.Formateurs.ToList(), "ID", "Nom");
            ViewBag.SalleID = new SelectList(context.Salles.ToList(), "ID", "Nom");
            return View();
        }

        // POST: FormationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Formation formation)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FormateurID = new SelectList(context.Formateurs, "ID", "Nom");
                ViewBag.SalleID = new SelectList(context.Salles, "ID", "Nom");
                return View(formation);
            }

            context.Formations.Add(formation);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: FormationController/Edit/5
        public ActionResult Edit(int id)
        {
            var formation = context.Formations.Find(id);
            if (formation == null) return NotFound();

            ViewBag.FormateurID = new SelectList(context.Formateurs, "ID", "Nom", formation.FormateurID);
            ViewBag.SalleID = new SelectList(context.Salles, "ID", "Nom", formation.SalleID);

            return View(formation);
        }

        // POST: FormationController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Formation formation)
        {
            try
            {
                var f = context.Formations.Find(id);
                if (f == null) return NotFound();

                f.Nom = formation.Nom;
                f.Description = formation.Description;
                f.DureeJours = formation.DureeJours;
                f.Prix = formation.Prix;
                f.FormateurID = formation.FormateurID;
                f.SalleID = formation.SalleID;

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.FormateurID = new SelectList(context.Formateurs, "ID", "Nom", formation.FormateurID);
                ViewBag.SalleID = new SelectList(context.Salles, "ID", "Nom", formation.SalleID);
                return View(formation);
            }
        }

        // GET: FormationController/Delete/5
        public ActionResult Delete(int id)
        {
            var formation = context.Formations
                .Include(f => f.Formateur)
                .Include(f => f.Salle)
                .FirstOrDefault(f => f.ID == id);

            if (formation == null) return NotFound();
            return View(formation);
        }

        // POST: FormationController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var formation = context.Formations.Find(id);
            if (formation == null) return NotFound();

            context.Formations.Remove(formation);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
