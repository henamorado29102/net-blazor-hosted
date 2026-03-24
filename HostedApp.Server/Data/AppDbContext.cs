using Microsoft.EntityFrameworkCore;
using HostedApp.Shared.Models;

namespace HostedApp.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}
