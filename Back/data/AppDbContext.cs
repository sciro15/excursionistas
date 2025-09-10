using Microsoft.EntityFrameworkCore;
using Prueba_tecnica.Models;

namespace Prueba_tecnica.Data;

public class AppDbContext : DbContext
{
    public DbSet<History> Histories { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}