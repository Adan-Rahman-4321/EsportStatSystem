using Microsoft.EntityFrameworkCore;
using PubgTournament.Models;

namespace EsportStatSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<MatchResult> MatchResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Team>()
                .HasMany(t => t.Players)
                .WithOne(p => p.Team)
                .HasForeignKey(p => p.TeamId);

            modelBuilder.Entity<Team>()
                .HasMany(t => t.MatchResults)
                .WithOne(mr => mr.Team)
                .HasForeignKey(mr => mr.TeamId);

            modelBuilder.Entity<Match>()
                .HasMany(m => m.Results)
                .WithOne(r => r.Match)
                .HasForeignKey(r => r.MatchId);
        }
    }
}
