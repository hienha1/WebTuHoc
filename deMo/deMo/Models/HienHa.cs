using Microsoft.EntityFrameworkCore;

namespace deMo.Models
{
    public class HienHa:DbContext
    {
        public HienHa(DbContextOptions<HienHa> options) : base(options)
        {
        }
        public DbSet<category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
    }
}
