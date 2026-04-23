using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TpEntity.Data;

namespace TpVols.Controllers
{
    public class TPController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TPController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // 1. Sélectionner les informations des pilotes
        public IActionResult Q1()
        {
            var result = _context.Pilotes.ToList();
            return View(result);
        }

        // 2. Pilotes qui habitent à Oujda
        public IActionResult Q2()
        {
            var result = _context.Pilotes
                .Where(p => p.ville == "Oujda")
                .ToList();
            return View(result);
        }

        // 3. Pilotes dont le nom contient M
        public IActionResult Q3()
        {
            var result = _context.Pilotes
                .Where(p => p.nom.Contains("M"))
                .ToList();
            return View(result);
        }

        // 4. Pilotes dont le numéro enregistré est un Fix
        // Hypothèse : fixe commence par 05
        public IActionResult Q4()
        {
            var result = _context.Pilotes
                .Where(p => p.tel.StartsWith("05"))
                .ToList();
            return View(result);
        }

        // 5. nump, code_postal, ville de tous les pilotes
        public IActionResult Q5()
        {
            var result = _context.Pilotes
                .Select(p => new
                {
                    p.nump,
                    p.code_postale,
                    p.ville
                })
                .ToList();

            return Json(result);
        }

        // 6. code postal et ville ordre croissant
        public IActionResult Q6()
        {
            var result = _context.Pilotes
                .OrderBy(p => p.code_postale)
                .Select(p => new
                {
                    p.code_postale,
                    p.ville
                })
                .ToList();

            return Json(result);
        }

        // 7. code postal croissant et ville décroissante
        public IActionResult Q7()
        {
            var result = _context.Pilotes
                .OrderBy(p => p.code_postale)
                .ThenByDescending(p => p.ville)
                .Select(p => new
                {
                    p.code_postale,
                    p.ville
                })
                .ToList();

            return Json(result);
        }

        // 8. Pilotes qui font le départ de leurs vols de Nice
        public IActionResult Q8()
        {
            var result = _context.Pilotes
                .Where(p => p.vols.Any(v => v.villeDep == "casa"))
                .ToList();

            return View(result);
        }

        // 9. Avions avec capacité < 200
        public IActionResult Q9()
        {
            var result = _context.Avions
                .Where(a => a.capacite < 200)
                .ToList();

            return View(result);
        }

        // 10. Types avion localisés à Paris
        public IActionResult Q10()
        {
            var result = _context.Avions
                .Where(a => a.ville == "oujda")
                .Select(a => a.type)
                .Distinct()
                .ToList();

            return Json(result);
        }

        // 11. Nombre des avions
        public IActionResult Q11()
        {
            var count = _context.Avions.Count();
            return Content($"Nombre des avions : {count}");
        }

        // 12. Nombre de vols par avion
        public IActionResult Q12()
        {
            var result = _context.Avions
                .Select(a => new
                {
                    a.id,
                    a.nom,
                    NombreVols = a.vols.Count
                })
                .ToList();

            return Json(result);
        }

        // 13. Capacité max, min, moyenne
        public IActionResult Q13()
        {
            var avionsAvecCapacite = _context.Avions.Where(a => a.capacite.HasValue);

            var max = avionsAvecCapacite.Max(a => a.Capacite);
            var min = avionsAvecCapacite.Min(a => a.Capacite);
            var avg = avionsAvecCapacite.Average(a => a.Capacite);

            return Json(new
            {
                CapaciteMax = max,
                CapaciteMin = min,
                CapaciteMoyenne = avg
            });
        }

        // 14. Pilotes dont le nom commence par A et composé de 8 caractères
        public IActionResult Q14()
        {
            var result = _context.Pilotes
                .Where(p => p.nom.StartsWith("A") && p.nom.Length == 8)
                .ToList();

            return View(result);
        }

        // 15. Avions dont la capacité n’est pas définie
        public IActionResult Q15()
        {
            var result = _context.Avions
                .Where(a => a.capacite == null)
                .ToList();

            return View(result);
        }

        // 16. Vols de l’année 2014
        public IActionResult Q16()
        {
            var result = _context.Vols
                .Where(v => v.jour.Year == 2014)
                .ToList();

            return View(result);
        }

        // 17. Informations des pilotes avec leurs vols
        public IActionResult Q17()
        {
            var result = _context.Pilotes
                .Include(p => p.vols)
                .ToList();

            return View(result);
        }

        // 18. Pilotes qui n’ont jamais fait un vol
        public IActionResult Q18()
        {
            var result = _context.Pilotes
                .Where(p => !p.vols.Any())
                .ToList();

            return View(result);
        }

        // 19. Pilotes qui ont un salaire plus grand que CHAFFA
        public IActionResult Q19()
        {
            var salaireChaffa = _context.Pilotes
                .Where(p => p.nom == "CHAFFA")
                .Select(p => p.salaire)
                .FirstOrDefault();

            var result = _context.Pilotes
                .Where(p => p.salaire > salaireChaffa)
                .ToList();

            return View(result);
        }

        // 20. Top 5 des avions par capacité
        public IActionResult Q20()
        {
            var result = _context.Avions
                .Where(a => a.capacite.HasValue)
                .OrderByDescending(a => a.Capacite)
                .Take(5)
                .ToList();

            return View(result);
        }

        // 21. Modifier la capacité de l’avion num 1 à 250
        public IActionResult Q21()
        {
            var avion = _context.Avions.FirstOrDefault(a => a.id == 1);

            if (avion == null)
                return Content("Avion non trouvé");

            avion.capacite = 250;
            _context.SaveChanges();

            return Content("Capacité de l'avion 1 modifiée à 250");
        }

        // 22. Supprimer tous les vols
        public IActionResult Q22()
        {
            var vols = _context.Vols.ToList();
            _context.Vols.RemoveRange(vols);
            _context.SaveChanges();

            return Content("Tous les vols ont ete supprimes");
        }
    }
}