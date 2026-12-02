using Microsoft.EntityFrameworkCore;
using trabalho_producao_leite.Components.Models;

namespace trabalho_producao_leite.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Animal> Animais { get; set; }
    public DbSet<ProducaoDiaria> Producoes { get; set; }
    public DbSet<AnimalProducao> AnimaisProducoes { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Animal>()
            .HasKey(a => a.IdAnimal);

        modelBuilder.Entity<ProducaoDiaria>()
            .HasKey(p => p.IdProducao);

        modelBuilder.Entity<AnimalProducao>()
            .HasKey(ap => new { ap.IdAnimal, ap.IdProducao });

        modelBuilder.Entity<AnimalProducao>()
            .HasOne(ap => ap.Animal)
            .WithMany(a => a.Producoes)
            .HasForeignKey(ap => ap.IdAnimal);

        modelBuilder.Entity<AnimalProducao>()
            .HasOne(ap => ap.ProducaoDiaria)
            .WithMany(p => p.Producoes)
            .HasForeignKey(ap => ap.IdProducao);

        modelBuilder.Entity<AnimalProducao>()
            .Property(ap => ap.Quantidade)
            .HasPrecision(10, 2);
    }
}