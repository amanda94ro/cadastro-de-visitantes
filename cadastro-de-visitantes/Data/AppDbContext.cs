using Microsoft.EntityFrameworkCore;
using cadastro_de_visitantes.Models;

namespace cadastro_de_visitantes.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Visitante> Visitantes { get; set; }
    }
}
