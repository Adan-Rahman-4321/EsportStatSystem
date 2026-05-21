using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PubgTournament.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public string LogoPath { get; set; } // e.g. "/uploads/logos/team1.png"

        // Cumulative stats
        public int TotalPlacementPoints { get; set; } = 0;
        public int TotalKillPoints { get; set; } = 0;
        public int ChickenDinners { get; set; } = 0;

        [NotMapped]
        public int TotalPoints => TotalPlacementPoints + TotalKillPoints;

        public virtual ICollection<Player> Players { get; set; } = new List<Player>();
        public virtual ICollection<MatchResult> MatchResults { get; set; } = new List<MatchResult>();
    }
}
