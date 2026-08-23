using Microsoft.EntityFrameworkCore;

namespace Turochkin50321.UI.Data
{
    public class XRayDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        public DbSet<EquipmentModel> XRays { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("");
        }
    }
}
