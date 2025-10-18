using GestionHuacales.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionHuacales.DAL
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }

        public DbSet<EntradasHuacales> EntradasHuacales { get; set; }
        public DbSet<TiposHuacales> TiposHuacales { get; set; }
        public DbSet<EntradasHuacalesDetalles> EntradasHuacalesDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TiposHuacales>().HasData(
                new List<TiposHuacales>()
                {
                    new() { TipoId = 1, Descripcion = "Huacales verdes" },
                    new() { TipoId = 2, Descripcion = "Huacales azules" },
                    new() { TipoId = 3, Descripcion = "Huacales negros" },
                }
            );
        }
    }
}
