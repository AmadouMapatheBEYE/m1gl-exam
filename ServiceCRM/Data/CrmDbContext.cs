using Microsoft.EntityFrameworkCore;
using ServiceCRM.Models;

namespace ServiceCRM.Data;

public class CrmDbContext(DbContextOptions<CrmDbContext> options) : DbContext(options)
{
    public DbSet<Client>      Clients      => Set<Client>();
    public DbSet<Interaction> Interactions => Set<Interaction>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Client>(e => {
            e.ToTable("clients", "crm");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nom).HasColumnName("nom");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.Telephone).HasColumnName("telephone");
            e.Property(x => x.Ville).HasColumnName("ville");
            e.Property(x => x.Pays).HasColumnName("pays");
            e.Property(x => x.TypeClient).HasColumnName("type_client");
            e.Property(x => x.ChiffreAffaires).HasColumnName("chiffre_affaires");
            e.Property(x => x.CommercialId).HasColumnName("commercial_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });
        m.Entity<Interaction>(e => {
            e.ToTable("interactions", "crm");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Sujet).HasColumnName("sujet");
            e.Property(x => x.Notes).HasColumnName("notes");
            e.Property(x => x.Type).HasColumnName("type");
            e.Property(x => x.ClientId).HasColumnName("client_id");
            e.Property(x => x.EmployeId).HasColumnName("employe_id");
            e.Property(x => x.DateInteraction).HasColumnName("date_interaction");
        });
    }
}
