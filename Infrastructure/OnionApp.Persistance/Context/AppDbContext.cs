using Microsoft.EntityFrameworkCore;
using OnionApp.Domain.Entities;

namespace OnionApp.Persistance.Context
{
    public class AppDbContext (DbContextOptions options) : DbContext(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
