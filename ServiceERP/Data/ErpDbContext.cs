using Microsoft.EntityFrameworkCore;
using ServiceERP.Models;

namespace ServiceERP.Data;

public class ErpDbContext(DbContextOptions<ErpDbContext> options) : DbContext(options)
{
    public DbSet<Produit>  Produits  => Set<Produit>();
    public DbSet<Commande> Commandes => Set<Commande>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Produit>(e => {
            e.ToTable("produits", "erp");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Reference).HasColumnName("reference");
            e.Property(x => x.Nom).HasColumnName("nom");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.Stock).HasColumnName("stock");
            e.Property(x => x.Actif).HasColumnName("actif");
            e.Property(x => x.Categorie).HasColumnName("categorie");
            e.Property(x => x.PrixHt).HasColumnName("prix_ht");
            e.Property(x => x.StockMin).HasColumnName("stock_min");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });
        m.Entity<Commande>(e => {
            e.ToTable("commandes", "erp");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Numero).HasColumnName("numero");
            e.Property(x => x.Statut).HasColumnName("statut");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.EmployeId).HasColumnName("employe_id");
            e.Property(x => x.MontantHt).HasColumnName("montant_ht");
            e.Property(x => x.MontantTtc).HasColumnName("montant_ttc");
            e.Property(x => x.DateCommande).HasColumnName("date_commande");
            e.Property(x => x.DateLivraison).HasColumnName("date_livraison");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
        m.Entity<Commande>(e => {
            e.ToTable("commandes", "erp");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.EmployeId).HasColumnName("employe_id");
            e.Property(x => x.MontantHt).HasColumnName("montant_ht");
            e.Property(x => x.MontantTtc).HasColumnName("montant_ttc");
            e.Property(x => x.DateCommande).HasColumnName("date_commande");
            e.Property(x => x.DateLivraison).HasColumnName("date_livraison");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}
