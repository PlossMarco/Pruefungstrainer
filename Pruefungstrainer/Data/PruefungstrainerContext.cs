using Microsoft.EntityFrameworkCore;
using Pruefungstrainer.Models;

namespace Pruefungstrainer.Data
{
    public class PruefungstrainerContext : DbContext
    {
        public PruefungstrainerContext(DbContextOptions<PruefungstrainerContext> options) : base(options)
        {
        }

        public DbSet<Frage> Fragen { get; set; }
        public DbSet<Antwortversuch> Antwortversuche { get; set; }
        public DbSet<Thema> Themen { get; set; }
    }
}