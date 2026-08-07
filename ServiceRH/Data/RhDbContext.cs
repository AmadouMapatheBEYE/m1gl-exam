using Microsoft.EntityFrameworkCore;
using ServiceRH.Models;

namespace ServiceRH.Data;

public class RhDbContext(DbContextOptions<RhDbContext> options) : DbContext(options)
{
    public DbSet<Employe>    Employes    => Set<Employe>();
    public DbSet<Departement> Departements => Set<Departement>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Employe>(e => {
            e.ToTable("employes", "rh");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.KeycloakId).HasColumnName("keycloak_id");
            e.Property(x => x.Nom).HasColumnName("nom");
            e.Property(x => x.Prenom).HasColumnName("prenom");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.Departement).HasColumnName("departement");
            e.Property(x => x.Poste).HasColumnName("poste");
            e.Property(x => x.Statut).HasColumnName("statut");
            e.Property(x => x.Salaire).HasColumnName("salaire");
            e.Property(x => x.DateEmbauche).HasColumnName("date_embauche");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });
        m.Entity<Departement>(e => {
            e.ToTable("departements", "rh");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nom).HasColumnName("nom");
            e.Property(x => x.Budget).HasColumnName("budget");
            e.Property(x => x.ResponsableId).HasColumnName("responsable_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}
