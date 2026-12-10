using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Projeto>().ToTable("Projetos");
        modelBuilder.Entity<Usuario>().ToTable("Usuarios");
    }
}
