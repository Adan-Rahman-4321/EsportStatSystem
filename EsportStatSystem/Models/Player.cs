using System.ComponentModel.DataAnnotations;

namespace PubgTournament.Models
{
    public class Player
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public int TeamId { get; set; }
        public Team Team { get; set; }
    }
}
