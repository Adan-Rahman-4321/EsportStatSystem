using EsportStatSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PubgTournament.Models;

namespace EsportStatSystem.Controllers
{
    public class MatchResultController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatchResultController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MatchResults/Create
        public IActionResult Create()
        {
            ViewBag.Matches = _context.Matches.ToList();
            ViewBag.Teams = _context.Teams.ToList();
            return View(new MatchResult()); // Ab model null nahi hoga
        }


        // POST: MatchResults/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MatchResult result)
        {
            if (ModelState.IsValid)
            {
                // Calculate Points
                result.PlacementPoints = PointsRules.PlacementPointsMap.ContainsKey(result.Placement)
                    ? PointsRules.PlacementPointsMap[result.Placement] : 0;

                result.KillPoints = result.Kills * PointsRules.KillPointValue;
                result.TotalPoints = result.PlacementPoints + result.KillPoints;

                if (result.Placement == 1)
                    result.ChickenDinner = true;

                _context.MatchResults.Add(result);
                _context.SaveChanges();
                return RedirectToAction(nameof(PerMatchRanking), new { matchId = result.MatchId });
            }

            ViewBag.Matches = _context.Matches.ToList();
            ViewBag.Teams = _context.Teams.ToList();
            return View(result);
        }

        // View Per Match Ranking
        public IActionResult PerMatchRanking(int matchId)
        {
            var ranking = _context.MatchResults
                .Include(r => r.Team)
                .Where(r => r.MatchId == matchId)
                .OrderByDescending(r => r.TotalPoints)
                .ToList();

            ViewBag.Match = _context.Matches.Find(matchId);
            return View(ranking);
        }

        // View Overall Ranking
        public IActionResult OverallRanking()
        {
            var ranking = _context.MatchResults
                .Include(r => r.Team)
                .GroupBy(r => r.Team)
                .Select(g => new
                {
                    Team = g.Key,
                    TotalKills = g.Sum(x => x.Kills),
                    TotalPlacementPoints = g.Sum(x => x.PlacementPoints),
                    TotalKillPoints = g.Sum(x => x.KillPoints),
                    TotalPoints = g.Sum(x => x.TotalPoints),
                    ChickenDinners = g.Count(x => x.ChickenDinner)
                })
                .OrderByDescending(x => x.TotalPoints)
                .ToList();

            return View(ranking);
        }

        // Download Ranking as Image
        public IActionResult DownloadRankingImage()
        {
            // This would need a JS approach: html2canvas in view → send as file
            // Here we just return the view; the JS will trigger download
            return RedirectToAction(nameof(OverallRanking));
        }
    }
}
