using csWorkshop4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace csWorkshop4.Controllers
{
    public class EtudiantController : Controller
    {
        private readonly ApplicationContext context;

        public EtudiantController(ApplicationContext context)
        {
            this.context = context;
        }

        // GET: EtudiantController
        public ActionResult Index()
        {
            return View(context.Etudiants.Include(e => e.Formation).ToList());
        }

        // GET: EtudiantController/Details/5
        public ActionResult Details(int id)
        {
            var etudiant = context.Etudiants.Include(e => e.Formation).FirstOrDefault(e => e.ID == id);
            return View(etudiant);
        }

        // GET: EtudiantController/Create
        public ActionResult Create()
        {
                    ViewBag.FormationID = context.Formations
            .Include(f => f.Formateur)
            .Include(f => f.Salle)
            .Select(f => new SelectListItem
            {
                Text = $"{f.Nom} - {f.Formateur.Nom} / {f.Salle.Nom}",
                Value = f.ID.ToString()
            }).ToList();


            return View();
        }

        // POST: EtudiantController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Etudiant etudiant)
        {
            try
            {
                if (context.Etudiants.Any(e => e.Email == etudiant.Email))
                {
                    ModelState.AddModelError("", "Un étudiant avec cet email existe déjà !");
                    ViewBag.FormationID = context.Formations.Select(f => new SelectListItem
                    {
                        Text = f.Nom,
                        Value = f.ID.ToString()
                    }).ToList();
                    return View(etudiant);
                }

                context.Etudiants.Add(etudiant);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EtudiantController/Edit/5
        public ActionResult Edit(int id)
        {
            var etudiant = context.Etudiants.Include(e => e.Formation).FirstOrDefault(e => e.ID == id);
            ViewBag.FormationID = context.Formations.Select(f => new SelectListItem
            {
                Text = f.Nom,
                Value = f.ID.ToString()
            }).ToList();
            return View(etudiant);
        }

        // POST: EtudiantController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Etudiant etudiant)
        {
            try
            {
                var e = context.Etudiants.Find(id);
                e.NomComplet = etudiant.NomComplet;
                e.Email = etudiant.Email;
                e.Telephone = etudiant.Telephone;
                e.DateNaissance = etudiant.DateNaissance;
                e.FormationID = etudiant.FormationID;
                context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EtudiantController/Delete/5
        public ActionResult Delete(int id)
        {
            var etudiant = context.Etudiants.Include(e => e.Formation).FirstOrDefault(e => e.ID == id);
            return View(etudiant);
        }

        // POST: EtudiantController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var etudiant = context.Etudiants.Find(id);
                context.Etudiants.Remove(etudiant);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        public IActionResult Desinscrire(int id)
        {
            var etudiant = context.Etudiants
                .Include(e => e.Formation)
                .FirstOrDefault(e => e.ID == id);

            if (etudiant == null)
                return NotFound();

            return View(etudiant);
        }
        [HttpPost, ActionName("Desinscrire")]
        [ValidateAntiForgeryToken]
        public IActionResult DesinscrireConfirmed(int id)
        {
            var etudiant = context.Etudiants.Find(id);
            if (etudiant != null)
            {
                etudiant.FormationID = null; // 🔁 Désinscrire simplement
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }


    }
}
