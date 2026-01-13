using GestorTareasBack.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace GestorTareasBack.Repository
{
    public class GestionTareasDbContext : DbContext
    {
        public GestionTareasDbContext (DbContextOptions<GestionTareasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categorias> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Categorias>().ToTable("Categorias");

            base.OnModelCreating(modelBuilder);
        }
    }
}
