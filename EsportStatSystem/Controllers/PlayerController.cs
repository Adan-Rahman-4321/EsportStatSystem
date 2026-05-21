using EsportStatSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PubgTournament.Models;

namespace EsportStatSystem.Controllers
{
    public class PlayerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlayerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Player
        public IActionResult Index()
        {
            var players = _context.Players.Include(p => p.Team).ToList();
            return View(players);
        }

        // GET: Player/Create
        public IActionResult Create()
        {
            ViewBag.Teams = new SelectList(_context.Teams, "Id", "Name");
            return View(new Player());
        }

        // POST: Player/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Player player)
        {
            ModelState.Remove("Team");
            if (ModelState.IsValid)
            {
                _context.Add(player);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Teams = new SelectList(_context.Teams, "Id", "Name", player.TeamId);
            return View(player);
        }


        // GET: Player/Edit/5
        public IActionResult Edit(int id)
        {
            var player = _context.Players.Find(id);
            if (player == null) return NotFound();

            ViewBag.Teams = new SelectList(_context.Teams, "TeamId", "Name", player.TeamId);
            return View(player);
        }

        // POST: Player/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Player player)
        {
            if (id != player.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(player);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Teams = new SelectList(_context.Teams, "TeamId", "Name", player.TeamId);
            return View(player);
        }

        // GET: Player/Delete/5
        public IActionResult Delete(int id)
        {
            var player = _context.Players.Include(p => p.Team).FirstOrDefault(p => p.Id == id);
            if (player == null) return NotFound();

            return View(player);
        }

        // POST: Player/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player != null)
            {
                _context.Players.Remove(player);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
