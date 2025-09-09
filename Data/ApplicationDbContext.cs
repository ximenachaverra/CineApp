using CineApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CineApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Aquí van tus tablas
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }
    }
}
