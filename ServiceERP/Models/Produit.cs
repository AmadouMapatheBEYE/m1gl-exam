using System.ComponentModel.DataAnnotations;

namespace ServiceERP.Models;

public class Produit
{
    [Key] public Guid    Id          { get; set; } = Guid.NewGuid();
    [Required] public string Reference { get; set; } = string.Empty;
    [Required] public string Nom     { get; set; } = string.Empty;
    public string?       Description { get; set; }
    public decimal       PrixHt      { get; set; }
    public int           Stock       { get; set; }
    public int           StockMin    { get; set; } = 5;
    public string?       Categorie   { get; set; }
    public bool          Actif       { get; set; } = true;
    public DateTime      CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime      UpdatedAt   { get; set; } = DateTime.UtcNow;
}

public class Commande
{
    [Key] public Guid    Id            { get; set; } = Guid.NewGuid();
    [Required] public string Numero    { get; set; } = string.Empty;
    public Guid?         ClientId      { get; set; }
    public Guid?         EmployeId     { get; set; }
    public string        Statut        { get; set; } = "brouillon";
    public decimal       MontantHt     { get; set; }
    public decimal       MontantTtc    { get; set; }
    public DateTime      DateCommande  { get; set; } = DateTime.UtcNow;
    public DateOnly?     DateLivraison { get; set; }
    public DateTime      CreatedAt     { get; set; } = DateTime.UtcNow;
}
