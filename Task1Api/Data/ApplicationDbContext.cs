using Microsoft.EntityFrameworkCore;
using Task1Api.Models;

namespace Task1Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(
                "Server=.;Database=Api_12;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }
    }
}
