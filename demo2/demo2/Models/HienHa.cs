using Microsoft.EntityFrameworkCore;

namespace demo2.Models
{
    public class HienHa:DbContext
    {
        public HienHa(DbContextOptions<HienHa> options) : base(options)
        {
        }
        public DbSet<product> Products { get; set; }
        public DbSet<customer> Customers { get; set; }
    }
}
