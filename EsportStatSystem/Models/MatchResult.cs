using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PubgTournament.Models
{
    public class MatchResult
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        [ValidateNever]
        public Match Match { get; set; }

        public int TeamId { get; set; }
        [ValidateNever]
        public Team Team { get; set; }

        public int Placement { get; set; }   // 1–16
        public int Kills { get; set; }
        public bool ChickenDinner { get; set; } = false;

        public int PlacementPoints { get; set; }
        public int KillPoints { get; set; }
        public int TotalPoints { get; set; }
    }
}
