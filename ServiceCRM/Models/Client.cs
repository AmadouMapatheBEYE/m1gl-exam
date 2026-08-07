using System.ComponentModel.DataAnnotations;

namespace ServiceCRM.Models;

public class Client
{
    [Key] public Guid    Id              { get; set; } = Guid.NewGuid();
    [Required] public string Nom         { get; set; } = string.Empty;
    public string?       Email           { get; set; }
    public string?       Telephone       { get; set; }
    public string?       Ville           { get; set; }
    public string?       Pays            { get; set; } = "Canada";
    public string        TypeClient      { get; set; } = "prospect";
    public decimal       ChiffreAffaires { get; set; }
    public Guid?         CommercialId    { get; set; }
    public DateTime      CreatedAt       { get; set; } = DateTime.UtcNow;
    public DateTime      UpdatedAt       { get; set; } = DateTime.UtcNow;
}

public class Interaction
{
    [Key] public Guid    Id               { get; set; } = Guid.NewGuid();
    [Required] public Guid ClientId       { get; set; }
    public Guid?         EmployeId        { get; set; }
    public string?       Type             { get; set; }
    public string?       Sujet            { get; set; }
    public string?       Notes            { get; set; }
    public DateTime      DateInteraction  { get; set; } = DateTime.UtcNow;
}
