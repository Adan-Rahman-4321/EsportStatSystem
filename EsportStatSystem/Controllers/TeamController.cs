using EsportStatSystem.Models;
using Microsoft.AspNetCore.Mvc;
using PubgTournament.Models;

namespace EsportStatSystem.Controllers
{
    public class TeamController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TeamController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Team
        public IActionResult Index()
        {
            var teams = _context.Teams.ToList();
            return View(teams);
        }

        // GET: Team/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Team/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Team team, IFormFile LogoFile)
        {
            // Ignore validation for LogoPath because it will be set manually
            ModelState.Remove("LogoPath");

            if (ModelState.IsValid)
            {
                if (LogoFile != null && LogoFile.Length > 0)
                {
                    var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "logos");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoFile.CopyToAsync(stream);
                    }

                    team.LogoPath = "/uploads/logos/" + fileName;
                }

                _context.Add(team);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(team);
        }


        // GET: Team/Edit/5
        public IActionResult Edit(int id)
        {
            var team = _context.Teams.Find(id);
            if (team == null) return NotFound();
            return View(team);
        }

        // POST: Team/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Team team, IFormFile? LogoFile)
        {
            if (id != team.Id) return NotFound();
            ModelState.Remove("LogoPath");

            if (ModelState.IsValid)
            {
                var existingTeam = await _context.Teams.FindAsync(id);
                if (existingTeam == null) return NotFound();

                // Name update
                existingTeam.Name = team.Name;

                // Agar naya logo upload hua hai tab hi replace karo
                if (LogoFile != null && LogoFile.Length > 0)
                {
                    var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "logos");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoFile.CopyToAsync(stream);
                    }

                    existingTeam.LogoPath = "/uploads/logos/" + fileName;
                }
                // Else — kuch mat karo, purana LogoPath preserve rahega

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(team);
        }


        // GET: Team/Delete/5
        public IActionResult Delete(int id)
        {
            var team = _context.Teams.Find(id);
            if (team == null) return NotFound();
            return View(team);
        }

        // POST: Team/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team != null)
            {
                _context.Teams.Remove(team);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
