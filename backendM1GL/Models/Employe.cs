using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backendM1GL.Models;

[Table("employes", Schema = "rh")]
public class Employe
{
    [Key] public Guid   Id           { get; set; } = Guid.NewGuid();
    public string?      KeycloakId   { get; set; }
    [Required] public string Nom     { get; set; } = string.Empty;
    [Required] public string Prenom  { get; set; } = string.Empty;
    [Required] public string Email   { get; set; } = string.Empty;
    public string?      Departement  { get; set; }
    public string?      Poste        { get; set; }
    public DateOnly?    DateEmbauche { get; set; }
    public decimal?     Salaire      { get; set; }
    public string       Statut       { get; set; } = "actif";
    public DateTime     CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime     UpdatedAt    { get; set; } = DateTime.UtcNow;
}

[Table("produits", Schema = "erp")]
public class Produit
{
    [Key] public Guid   Id          { get; set; } = Guid.NewGuid();
    [Required] public string Reference { get; set; } = string.Empty;
    [Required] public string Nom    { get; set; } = string.Empty;
    public string?      Description { get; set; }
    public decimal      PrixHt      { get; set; }
    public int          Stock       { get; set; }
    public int          StockMin    { get; set; } = 5;
    public string?      Categorie   { get; set; }
    public bool         Actif       { get; set; } = true;
    public DateTime     CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime     UpdatedAt   { get; set; } = DateTime.UtcNow;
}

[Table("commandes", Schema = "erp")]
public class Commande
{
    [Key] public Guid   Id             { get; set; } = Guid.NewGuid();
    [Required] public string Numero    { get; set; } = string.Empty;
    public Guid?        ClientId       { get; set; }
    public Guid?        EmployeId      { get; set; }
    public string       Statut         { get; set; } = "brouillon";
    public decimal      MontantHt      { get; set; }
    public decimal      MontantTtc     { get; set; }
    public DateTime     DateCommande   { get; set; } = DateTime.UtcNow;
    public DateOnly?    DateLivraison  { get; set; }
    public DateTime     CreatedAt      { get; set; } = DateTime.UtcNow;
}

[Table("clients", Schema = "crm")]
public class Client
{
    [Key] public Guid   Id               { get; set; } = Guid.NewGuid();
    [Required] public string Nom         { get; set; } = string.Empty;
    public string?      Email            { get; set; }
    public string?      Telephone        { get; set; }
    public string?      Ville            { get; set; }
    public string?      Pays             { get; set; } = "Canada";
    public string       TypeClient       { get; set; } = "prospect";
    public decimal      ChiffreAffaires  { get; set; }
    public Guid?        CommercialId     { get; set; }
    public DateTime     CreatedAt        { get; set; } = DateTime.UtcNow;
    public DateTime     UpdatedAt        { get; set; } = DateTime.UtcNow;
}

[Table("events", Schema = "audit")]
public class AuditEvent
{
    [Key] public Guid   Id         { get; set; } = Guid.NewGuid();
    public string?      UserId     { get; set; }
    public string?      Username   { get; set; }
    [Required] public string Action { get; set; } = string.Empty;
    public string?      Resource   { get; set; }
    public string?      ResourceId { get; set; }
    public string?      Details    { get; set; }
    public string?      IpAddress  { get; set; }
    public DateTime     CreatedAt  { get; set; } = DateTime.UtcNow;
}
