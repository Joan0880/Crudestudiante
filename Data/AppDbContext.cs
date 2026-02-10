using Microsoft.EntityFrameworkCore;
using Crudestudiante.Models;

namespace Crudestudiante.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Estudiante> Estudiantes { get; set; }
}
