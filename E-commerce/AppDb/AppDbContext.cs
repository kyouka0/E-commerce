using E_commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.AppDb
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Products> products { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<CustomerProfile> customersProfile { get; set; }
    }
}
