namespace PubgTournament.Models
{
    public class Match
    {
        public int Id { get; set; }
        public int RoundNumber { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<MatchResult> Results { get; set; } = new List<MatchResult>();
    }
}
