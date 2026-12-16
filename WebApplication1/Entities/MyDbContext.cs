using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Entities
{

    public class MyDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=26-ALT-DT;Database=AdventureWorksLT2025;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Product> Product { get; set; }
    }


    [Table("Product", Schema = "SalesLT")]
    public class Product()
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
    }
}
