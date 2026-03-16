using Microsoft.EntityFrameworkCore;

namespace Order_Management.Data.ApplicationDbContext
{
    public class appDbContext : DbContext
    {
        public appDbContext(DbContextOptions<appDbContext> options):base(options) 
        { }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }

    }
}
