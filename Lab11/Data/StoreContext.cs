using Lab11.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab11.Data
{
    public class StoreContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAB1508-23\\SQLEXPRESS; Database=LAB11DB; " +
                "Integrated Security=True;Trust Server Certificate=True ");
        }
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Detail> Details { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
