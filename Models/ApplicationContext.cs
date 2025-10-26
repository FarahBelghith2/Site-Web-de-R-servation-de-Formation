using Microsoft.EntityFrameworkCore;

namespace csWorkshop4.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<Formateur> Formateurs { get; set; }
        public DbSet<Salle> Salles { get; set; }
        public DbSet<Formation> Formations { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Etudiant>()
                .HasOne(e => e.Formation)
                .WithMany(f => f.Etudiants)
                .HasForeignKey(e => e.FormationID)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }
}
