using System.ComponentModel.DataAnnotations;

namespace ServiceRH.Models;

public class Employe
{
    [Key] public Guid    Id           { get; set; } = Guid.NewGuid();
    public string?       KeycloakId   { get; set; }
    [Required] public string Nom      { get; set; } = string.Empty;
    [Required] public string Prenom   { get; set; } = string.Empty;
    [Required] public string Email    { get; set; } = string.Empty;
    public string?       Departement  { get; set; }
    public string?       Poste        { get; set; }
    public DateOnly?     DateEmbauche { get; set; }
    public decimal?      Salaire      { get; set; }
    public string        Statut       { get; set; } = "actif";
    public DateTime      CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime      UpdatedAt    { get; set; } = DateTime.UtcNow;
}

public class Departement
{
    [Key] public Guid    Id            { get; set; } = Guid.NewGuid();
    [Required] public string Nom       { get; set; } = string.Empty;
    public Guid?         ResponsableId { get; set; }
    public decimal?      Budget        { get; set; }
    public DateTime      CreatedAt     { get; set; } = DateTime.UtcNow;
}
