using CarteleraApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CarteleraApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<CarteleraItem> Cartelera => Set<CarteleraItem>();
    }
}
