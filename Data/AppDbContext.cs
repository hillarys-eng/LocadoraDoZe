using LocadoraZe.API.Controllers.Models;
using Microsoft.EntityFrameworkCore;

namespace LocadoraZe.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext
           (DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Clientes> Clientes { get; set; }

        public DbSet<Patinetes> Patinetes { get; set; }

        public DbSet<Locacoes> Locacoes { get; set; }
    }
}