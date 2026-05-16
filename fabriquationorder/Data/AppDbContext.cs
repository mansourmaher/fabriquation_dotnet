using Microsoft.EntityFrameworkCore;
using FabricationDotNet.Models;

namespace FabricationDotNet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produit> Produits { get; set; }
    public DbSet<Machine> Machines { get; set; }
    public DbSet<Employe> Employes { get; set; }
    public DbSet<OrdreFabrication> OrdresFabrication { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Machine
        modelBuilder.Entity<Machine>().ToTable("machine");
        modelBuilder.Entity<Machine>().Property(m => m.Id).HasColumnName("id");
        modelBuilder.Entity<Machine>().Property(m => m.Nom).HasColumnName("nom");
        modelBuilder.Entity<Machine>().Property(m => m.Etat).HasColumnName("etat");
        modelBuilder.Entity<Machine>().Property(m => m.DerniereMaintenance).HasColumnName("derniere_maintenance");

        // Produit
        modelBuilder.Entity<Produit>().ToTable("produit");
        modelBuilder.Entity<Produit>().Property(p => p.Id).HasColumnName("id");
        modelBuilder.Entity<Produit>().Property(p => p.Nom).HasColumnName("nom");
        modelBuilder.Entity<Produit>().Property(p => p.Type).HasColumnName("type");
        modelBuilder.Entity<Produit>().Property(p => p.Stock).HasColumnName("stock");
        modelBuilder.Entity<Produit>().Property(p => p.Fournisseur).HasColumnName("fournisseur");

        // Employe
        modelBuilder.Entity<Employe>().ToTable("employe");
        modelBuilder.Entity<Employe>().Property(e => e.Id).HasColumnName("id");
        modelBuilder.Entity<Employe>().Property(e => e.Nom).HasColumnName("nom");
        modelBuilder.Entity<Employe>().Property(e => e.Poste).HasColumnName("poste");
        modelBuilder.Entity<Employe>().Property(e => e.MachineAssigneeId).HasColumnName("machine_id");

        // OrdreFabrication
        modelBuilder.Entity<OrdreFabrication>().ToTable("ordre_fabrication");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.Id).HasColumnName("id");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.Projet).HasColumnName("projet");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.Quantite).HasColumnName("quantite");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.Date).HasColumnName("date");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.Etat).HasColumnName("etat");
        modelBuilder.Entity<OrdreFabrication>().Property(o => o.ProduitId).HasColumnName("produit_id");
    }
}