using Microsoft.EntityFrameworkCore;
using backendM1GL.Models;

namespace backendM1GL.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employe>    Employes    => Set<Employe>();
    public DbSet<Produit>    Produits    => Set<Produit>();
    public DbSet<Client>     Clients     => Set<Client>();
    public DbSet<Commande>   Commandes   => Set<Commande>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // ── Employe ───────────────────────────────────────────────────────────
        model.Entity<Employe>(e =>
        {
            e.ToTable("employes", "rh");
            e.Property(x => x.KeycloakId).HasColumnName("keycloak_id");
            e.Property(x => x.DateEmbauche).HasColumnName("date_embauche");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        // ── Produit ───────────────────────────────────────────────────────────
        model.Entity<Produit>(e =>
        {
            e.ToTable("produits", "erp");
            e.Property(x => x.PrixHt).HasColumnName("prix_ht");
            e.Property(x => x.StockMin).HasColumnName("stock_min");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        // ── Commande ──────────────────────────────────────────────────────────
        model.Entity<Commande>(e =>
        {
            e.ToTable("commandes", "erp");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.EmployeId).HasColumnName("employe_id");
            e.Property(x => x.MontantHt).HasColumnName("montant_ht");
            e.Property(x => x.MontantTtc).HasColumnName("montant_ttc");
            e.Property(x => x.DateCommande).HasColumnName("date_commande");
            e.Property(x => x.DateLivraison).HasColumnName("date_livraison");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });

        // ── Client ────────────────────────────────────────────────────────────
        model.Entity<Client>(e =>
        {
            e.ToTable("clients", "crm");
            e.Property(x => x.TypeClient).HasColumnName("type_client");
            e.Property(x => x.ChiffreAffaires).HasColumnName("chiffre_affaires");
            e.Property(x => x.CommercialId).HasColumnName("commercial_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        // ── AuditEvent ────────────────────────────────────────────────────────
        model.Entity<AuditEvent>(e =>
        {
            e.ToTable("events", "audit");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.ResourceId).HasColumnName("resource_id");
            e.Property(x => x.IpAddress).HasColumnName("ip_address");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}
