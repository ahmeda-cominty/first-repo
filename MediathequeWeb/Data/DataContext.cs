using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class DataContext : DbContext
{
    private const string DbPath = "data.sqlite";

    public DbSet<Adherent> Adherents { get; set; } = null!;
    public DbSet<Auteur> Auteurs { get; set; } = null!;
    public DbSet<Oeuvre> Oeuvres { get; set; } = null!;
    public DbSet<Exemplaire> Exemplaires { get; set; } = null!;
    public DbSet<Emprunt> Emprunts { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={DbPath}");
    }
   
}