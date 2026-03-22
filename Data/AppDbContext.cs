using Microsoft.EntityFrameworkCore;

namespace CrudBlazorServer10.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }

    public DbSet<Product> Products => Set<Product>();
}
