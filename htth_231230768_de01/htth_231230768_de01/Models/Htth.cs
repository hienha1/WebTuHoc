using Microsoft.EntityFrameworkCore;

namespace htth_231230768_de01.Models
{
    public class Htth:DbContext
    {
        public Htth(DbContextOptions<Htth> options) : base(options)
        {
        }
        public DbSet<HtthComputer> HtthComputers { get; set; }
    }
}
