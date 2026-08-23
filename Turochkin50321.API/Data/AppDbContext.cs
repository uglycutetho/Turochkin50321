using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;

namespace Turochkin50321.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Turochkin50321.Domain.Entities.Category> Categories { get; set; }

    public DbSet<XRay> XRays { get; set; }

    public DbSet<Turochkin50321.Domain.Entities.Manufacturer> Manufacturers { get; set; }

}
