using EsportStatSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PubgTournament.Models;

namespace EsportStatSystem.Controllers
{
    public class MatchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Match
        public IActionResult Index()
        {
            var matches = _context.Matches
                .Include(m => m.Results)
                .OrderByDescending(m => m.PlayedAt)
                .ToList();

            return View(matches);
        }

        // GET: Match/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Match/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Match match)
        {
            if (ModelState.IsValid)
            {
                _context.Matches.Add(match);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(match);
        }

        // GET: Match/Details/5
        public IActionResult Details(int id)
        {
            var match = _context.Matches
                .Include(m => m.Results)
                    .ThenInclude(r => r.Team)
                .FirstOrDefault(m => m.Id == id);

            if (match == null)
                return NotFound();

            return View(match);
        }

        // GET: Match/Delete/5
        public IActionResult Delete(int id)
        {
            var match = _context.Matches.Find(id);
            if (match == null)
                return NotFound();

            return View(match);
        }

        // POST: Match/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var match = _context.Matches
                .Include(m => m.Results)
                .FirstOrDefault(m => m.Id == id);

            if (match != null)
            {
                _context.MatchResults.RemoveRange(match.Results);
                _context.Matches.Remove(match);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
